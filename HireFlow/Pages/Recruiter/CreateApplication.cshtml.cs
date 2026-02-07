using HireFlow.Models;
using HireFlow.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HireFlow.Pages.Recruiter;

public class CreateApplicationModel : PageModel
{
    private readonly IJobApplicationService _applicationService;
    private readonly ICandidateService _candidateService;
    private readonly IJobService _jobService;
    private readonly IJobMatchingService _matchingService;

    public CreateApplicationModel(
        IJobApplicationService applicationService,
        ICandidateService candidateService,
        IJobService jobService,
        IJobMatchingService matchingService)
    {
        _applicationService = applicationService;
        _candidateService = candidateService;
        _jobService = jobService;
        _matchingService = matchingService;
    }

    [BindProperty]
    public JobApplication Application { get; set; } = new();

    [BindProperty]
    public int CandidateId { get; set; }

    [BindProperty]
    public int JobId { get; set; }

    public Candidate? Candidate { get; set; }
    public Job? Job { get; set; }
    public JobMatchResult? MatchResult { get; set; }
    public List<SelectListItem> Candidates { get; set; } = new();
    public List<SelectListItem> Jobs { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int? candidateId = null, int? jobId = null)
    {
        await LoadSelectLists();

        if (candidateId.HasValue)
        {
            CandidateId = candidateId.Value;
            Candidate = await _candidateService.GetCandidateByIdAsync(candidateId.Value);
        }

        if (jobId.HasValue)
        {
            JobId = jobId.Value;
            Job = await _jobService.GetJobByIdAsync(jobId.Value);
        }

        // Calculate match score if both are selected
        if (candidateId.HasValue && jobId.HasValue)
        {
            MatchResult = await _matchingService.CalculateMatchScoreAsync(candidateId.Value, jobId.Value);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadSelectLists();

        if (CandidateId == 0 || JobId == 0)
        {
            ErrorMessage = "Будь ласка, оберіть кандидата та вакансію";
            return Page();
        }

        try
        {
            // Check if application already exists
            var existingApplications = await _applicationService.GetApplicationsForCandidateAsync(CandidateId);
            if (existingApplications.Any(a => a.JobId == JobId))
            {
                ErrorMessage = "Заявка цього кандидата на дану вакансію вже існує";
                Candidate = await _candidateService.GetCandidateByIdAsync(CandidateId);
                Job = await _jobService.GetJobByIdAsync(JobId);
                return Page();
            }

            // Calculate match score
            var matchResult = await _matchingService.CalculateMatchScoreAsync(CandidateId, JobId);

            Application.CandidateId = CandidateId;
            Application.JobId = JobId;
            Application.MatchScore = matchResult.MatchScore;
            Application.MatchDetails = matchResult.MatchDetails;

            var created = await _applicationService.CreateApplicationAsync(Application);

            return RedirectToPage("/Recruiter/ViewApplication", new { id = created.Id });
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Помилка при створенні заявки: {ex.Message}";
            Candidate = await _candidateService.GetCandidateByIdAsync(CandidateId);
            Job = await _jobService.GetJobByIdAsync(JobId);
            return Page();
        }
    }

    private async Task LoadSelectLists()
    {
        var allCandidates = await _candidateService.GetAllCandidatesAsync();
        Candidates = allCandidates.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = $"{c.FullName} ({c.Email})"
        }).ToList();

        var allJobs = await _jobService.GetAllJobsAsync();
        var openJobs = allJobs.Where(j => j.Status == JobStatus.Open);
        Jobs = openJobs.Select(j => new SelectListItem
        {
            Value = j.Id.ToString(),
            Text = $"{j.Title} - {j.Department}"
        }).ToList();
    }
}
