using HireFlow.Models;
using HireFlow.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HireFlow.Pages.Recruiter;

public class EditJobModel : PageModel
{
    private readonly IJobService _jobService;
    private readonly IUserService _userService;

    public EditJobModel(IJobService jobService, IUserService userService)
    {
        _jobService = jobService;
        _userService = userService;
    }

    [BindProperty]
    public Job Job { get; set; } = null!;

    public User CurrentUser { get; set; } = null!;
    public List<SelectListItem> Priorities { get; set; } = new();
    public List<SelectListItem> HiringManagers { get; set; } = new();
    public List<SelectListItem> EmploymentTypes { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // Отримуємо поточного користувача (симуляція)
        CurrentUser = await _userService.GetUserByIdAsync(1); // ID 1 = Olena Ivanenko (Recruiter)

        var job = await _jobService.GetJobByIdAsync(id);
        if (job == null)
        {
            TempData["ErrorMessage"] = "Вакансію не знайдено";
            return RedirectToPage("/Recruiter/Dashboard");
        }

        // Перевіряємо, чи належить вакансія цьому рекрутеру
        if (job.RecruiterId != CurrentUser.Id)
        {
            TempData["ErrorMessage"] = "У вас немає доступу до цієї вакансії";
            return RedirectToPage("/Recruiter/Dashboard");
        }

        // Перевіряємо, чи можна редагувати
        if (job.Status != JobStatus.Draft && job.Status != JobStatus.NeedsRevision)
        {
            TempData["ErrorMessage"] = "Редагувати можна лише вакансії зі статусом 'Чернетка' або 'Потрібна доробка'";
            return RedirectToPage("/Recruiter/ViewJob", new { id });
        }

        Job = job;
        await LoadSelectLists();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string action)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectLists();
            return Page();
        }

        try
        {
            CurrentUser = await _userService.GetUserByIdAsync(1);

            // Оновлюємо вакансію
            await _jobService.UpdateJobAsync(Job, CurrentUser.Id);

            // Якщо action = "submit", відправляємо на погодження
            if (action == "submit")
            {
                await _jobService.SubmitForApprovalAsync(Job.Id, CurrentUser.Id);
                TempData["SuccessMessage"] = "Вакансію оновлено та відправлено на погодження";
            }
            else
            {
                TempData["SuccessMessage"] = "Вакансію успішно оновлено";
            }

            return RedirectToPage("/Recruiter/ViewJob", new { id = Job.Id });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadSelectLists();
            return Page();
        }
    }

    private async Task LoadSelectLists()
    {
        // Пріоритети
        Priorities = new List<SelectListItem>
        {
            new SelectListItem { Text = "Низька", Value = JobPriority.Low.ToString() },
            new SelectListItem { Text = "Середня", Value = JobPriority.Medium.ToString() },
            new SelectListItem { Text = "Висока", Value = JobPriority.High.ToString() },
            new SelectListItem { Text = "Критична", Value = JobPriority.Critical.ToString() }
        };

        // Hiring Managers
        var hiringManagers = await _userService.GetUsersByRoleAsync(UserRole.HiringManager);
        HiringManagers = hiringManagers.Select(u => new SelectListItem
        {
            Text = u.FullName,
            Value = u.Id.ToString()
        }).ToList();

        // Типи зайнятості
        EmploymentTypes = new List<SelectListItem>
        {
            new SelectListItem { Text = "Full-time", Value = "Full-time" },
            new SelectListItem { Text = "Part-time", Value = "Part-time" },
            new SelectListItem { Text = "Contract", Value = "Contract" },
            new SelectListItem { Text = "Internship", Value = "Internship" }
        };
    }
}
