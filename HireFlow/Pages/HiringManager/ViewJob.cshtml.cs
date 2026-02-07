using HireFlow.Models;
using HireFlow.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HireFlow.Pages.HiringManager;

public class ViewJobModel : PageModel
{
    private readonly IJobService _jobService;
    private readonly IUserService _userService;

    public ViewJobModel(IJobService jobService, IUserService userService)
    {
        _jobService = jobService;
        _userService = userService;
    }

    public Job Job { get; set; } = null!;
    public User CurrentUser { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // Отримуємо поточного користувача (симуляція)
        CurrentUser = await _userService.GetUserByIdAsync(2); // ID 2 = Andriy Petrenko (Hiring Manager)

        var job = await _jobService.GetJobByIdAsync(id);
        if (job == null)
        {
            TempData["ErrorMessage"] = "Вакансію не знайдено";
            return RedirectToPage("/HiringManager/Dashboard");
        }

        // Перевіряємо, чи належить вакансія цьому Hiring Manager
        if (job.HiringManagerId != CurrentUser.Id)
        {
            TempData["ErrorMessage"] = "У вас немає доступу до цієї вакансії";
            return RedirectToPage("/HiringManager/Dashboard");
        }

        Job = job;
        return Page();
    }
}
