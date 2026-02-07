using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using HireFlow.Models;
using HireFlow.Services;

namespace HireFlow.Pages.Recruiter;

/// <summary>
/// Сторінка створення нової вакансії
/// </summary>
public class CreateJobModel : PageModel
{
    private readonly IJobService _jobService;
    private readonly IUserService _userService;

    public CreateJobModel(IJobService jobService, IUserService userService)
    {
        _jobService = jobService;
        _userService = userService;
    }

    [BindProperty]
    public Job Job { get; set; } = new();

    public List<SelectListItem> HiringManagers { get; set; } = new();
    public List<SelectListItem> Priorities { get; set; } = new();
    public List<SelectListItem> EmploymentTypes { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        await LoadSelectLists();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectLists();
            return Page();
        }

        try
        {
            // Для демонстрації використовуємо ID=1 (рекрутер Олена)
            const int currentUserId = 1;
            
            var createdJob = await _jobService.CreateJobAsync(Job, currentUserId);
            
            TempData["SuccessMessage"] = $"Вакансію '{createdJob.Title}' успішно створено!";
            
            return RedirectToPage("/Recruiter/ViewJob", new { id = createdJob.Id });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, $"Помилка при створенні вакансії: {ex.Message}");
            await LoadSelectLists();
            return Page();
        }
    }

    private async Task LoadSelectLists()
    {
        // Завантаження списку Hiring Managers
        var hiringManagers = await _userService.GetAllHiringManagersAsync();
        HiringManagers = hiringManagers.Select(hm => new SelectListItem
        {
            Value = hm.Id.ToString(),
            Text = $"{hm.FullName} ({hm.Department})"
        }).ToList();

        // Список пріоритетів
        Priorities = Enum.GetValues<JobPriority>()
            .Select(p => new SelectListItem
            {
                Value = ((int)p).ToString(),
                Text = p switch
                {
                    JobPriority.Low => "Низький",
                    JobPriority.Medium => "Середній",
                    JobPriority.High => "Високий",
                    JobPriority.Critical => "Критичний",
                    _ => p.ToString()
                }
            }).ToList();

        // Типи зайнятості
        EmploymentTypes = new List<SelectListItem>
        {
            new SelectListItem { Value = "Full-time", Text = "Повна зайнятість" },
            new SelectListItem { Value = "Part-time", Text = "Часткова зайнятість" },
            new SelectListItem { Value = "Contract", Text = "Контракт" },
            new SelectListItem { Value = "Freelance", Text = "Фріланс" }
        };
    }
}
