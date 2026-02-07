using HireFlow.Models;
using HireFlow.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HireFlow.Pages.Recruiter;

public class AddCandidateModel : PageModel
{
    private readonly ICandidateService _candidateService;
    private readonly IResumeParserService _resumeParserService;
    private readonly IJobMatchingService _jobMatchingService;

    public AddCandidateModel(
        ICandidateService candidateService,
        IResumeParserService resumeParserService,
        IJobMatchingService jobMatchingService)
    {
        _candidateService = candidateService;
        _resumeParserService = resumeParserService;
        _jobMatchingService = jobMatchingService;
    }

    [BindProperty]
    public Candidate Candidate { get; set; } = new();

    [BindProperty]
    public IFormFile? ResumeFile { get; set; }

    [BindProperty]
    public bool ParseResume { get; set; } = true;

    public DuplicateCheckResult? DuplicateCheck { get; set; }
    public List<JobMatchResult> RecommendedJobs { get; set; } = new();
    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            // Перевірка на дубліків
            DuplicateCheck = await _candidateService.CheckDuplicatesAsync(
                Candidate.Email, 
                Candidate.FullName, 
                Candidate.Phone,
                Candidate.LinkedInUrl);

            if (DuplicateCheck.HasDuplicates)
            {
                ErrorMessage = "Знайдено можливі дубліки! Перевірте список нижче.";
                return Page();
            }

            // Парсинг резюме (якщо завантажено файл)
            if (ResumeFile != null && ParseResume)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "resumes");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = $"{Guid.NewGuid()}_{ResumeFile.FileName}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ResumeFile.CopyToAsync(stream);
                }

                Candidate.ResumeFilePath = $"/uploads/resumes/{uniqueFileName}";
                Candidate.ResumeFileName = ResumeFile.FileName;

                // Спроба парсингу (якщо це .txt файл)
                if (Path.GetExtension(ResumeFile.FileName).ToLower() == ".txt")
                {
                    try
                    {
                        var parseResult = await _resumeParserService.ParseResumeAsync(filePath);
                        
                        if (parseResult.Success)
                        {
                            // Автозаповнення полів з резюме
                            if (string.IsNullOrWhiteSpace(Candidate.Email) && !string.IsNullOrWhiteSpace(parseResult.Email))
                                Candidate.Email = parseResult.Email;

                            if (string.IsNullOrWhiteSpace(Candidate.Phone) && !string.IsNullOrWhiteSpace(parseResult.Phone))
                                Candidate.Phone = parseResult.Phone;

                            if (!string.IsNullOrWhiteSpace(parseResult.FullName))
                            {
                                var nameParts = parseResult.FullName.Split(' ', 2);
                                if (string.IsNullOrWhiteSpace(Candidate.FirstName))
                                    Candidate.FirstName = nameParts[0];
                                if (nameParts.Length > 1 && string.IsNullOrWhiteSpace(Candidate.LastName))
                                    Candidate.LastName = nameParts[1];
                            }

                            if (parseResult.Skills.Any() && string.IsNullOrWhiteSpace(Candidate.Skills))
                                Candidate.Skills = string.Join(", ", parseResult.Skills);

                            if (parseResult.YearsOfExperience.HasValue && Candidate.YearsOfExperience == 0)
                                Candidate.YearsOfExperience = parseResult.YearsOfExperience.Value;

                            if (!string.IsNullOrWhiteSpace(parseResult.LinkedInUrl) && string.IsNullOrWhiteSpace(Candidate.LinkedInUrl))
                                Candidate.LinkedInUrl = parseResult.LinkedInUrl;

                            if (!string.IsNullOrWhiteSpace(parseResult.CurrentPosition))
                                Candidate.CurrentPosition = parseResult.CurrentPosition;

                            if (!string.IsNullOrWhiteSpace(parseResult.CurrentCompany))
                                Candidate.CurrentCompany = parseResult.CurrentCompany;
                        }
                    }
                    catch
                    {
                        // Ігноруємо помилки парсингу, продовжуємо з ручними даними
                    }
                }
            }

            // Збереження кандидата
            var savedCandidate = await _candidateService.CreateCandidateAsync(Candidate);

            // Отримання рекомендованих вакансій
            RecommendedJobs = await _jobMatchingService.FindBestJobsForCandidateAsync(savedCandidate.Id, 3);

            SuccessMessage = $"Кандидата {savedCandidate.FullName} успішно додано!";

            // Якщо є гарні збіги, показуємо їх
            if (RecommendedJobs.Any(j => j.MatchScore >= 70))
            {
                SuccessMessage += " Знайдено підходящі вакансії!";
                return Page(); // Залишаємось на сторінці, щоб показати рекомендації
            }

            return RedirectToPage("/Recruiter/ViewCandidate", new { id = savedCandidate.Id });
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Помилка при додаванні кандидата: {ex.Message}";
            return Page();
        }
    }

    public async Task<IActionResult> OnPostMergeDuplicatesAsync(int primaryId, int duplicateId)
    {
        try
        {
            await _candidateService.MergeCandidatesAsync(primaryId, duplicateId);
            return RedirectToPage("/Recruiter/ViewCandidate", new { id = primaryId });
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Помилка при об'єднанні профілів: {ex.Message}";
            return Page();
        }
    }
}
