using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HireFlow.Models;
using HireFlow.Services;

namespace HireFlow.Pages.HiringManager;

/// <summary>
/// Сторінка розгляду та погодження вакансії
/// </summary>
public class ReviewJobModel : PageModel
{
    private readonly IJobService _jobService;
    private readonly IUserService _userService;

    public ReviewJobModel(IJobService jobService, IUserService userService)
    {
        _jobService = jobService;
        _userService = userService;
    }

    public Job Job { get; set; } = null!;
    public User CurrentUser { get; set; } = null!;

    [BindProperty]
    public string? Comment { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // Для демонстрації використовуємо ID=2 (Hiring Manager Андрій)
        const int currentUserId = 2;
        
        CurrentUser = await _userService.GetUserByIdAsync(currentUserId) ?? new User();
        
        var job = await _jobService.GetJobByIdAsync(id);
        if (job == null)
        {
            return NotFound();
        }

        Job = job;

        // Перевірка прав доступу
        if (job.HiringManagerId != currentUserId)
        {
            TempData["ErrorMessage"] = "Ви не маєте доступу до цієї вакансії";
            return RedirectToPage("/HiringManager/Dashboard");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostApproveAsync(int id)
    {
        const int currentUserId = 2;

        try
        {
            await _jobService.ApproveJobAsync(id, currentUserId, Comment);
            TempData["SuccessMessage"] = "Вакансію успішно погоджено та опубліковано!";
            return RedirectToPage("/HiringManager/Dashboard");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Помилка: {ex.Message}";
            return RedirectToPage(new { id });
        }
    }

    public async Task<IActionResult> OnPostRejectAsync(int id)
    {
        const int currentUserId = 2;

        if (string.IsNullOrWhiteSpace(Comment))
        {
            TempData["ErrorMessage"] = "Будь ласка, вкажіть причину відхилення";
            return RedirectToPage(new { id });
        }

        try
        {
            await _jobService.RejectJobAsync(id, currentUserId, Comment);
            TempData["SuccessMessage"] = "Вакансію відхилено";
            return RedirectToPage("/HiringManager/Dashboard");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Помилка: {ex.Message}";
            return RedirectToPage(new { id });
        }
    }

    public async Task<IActionResult> OnPostRequestRevisionAsync(int id)
    {
        const int currentUserId = 2;

        if (string.IsNullOrWhiteSpace(Comment))
        {
            TempData["ErrorMessage"] = "Будь ласка, вкажіть, що потрібно виправити";
            return RedirectToPage(new { id });
        }

        try
        {
            await _jobService.RequestRevisionAsync(id, currentUserId, Comment);
            TempData["SuccessMessage"] = "Вакансію повернуто на доопрацювання";
            return RedirectToPage("/HiringManager/Dashboard");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Помилка: {ex.Message}";
            return RedirectToPage(new { id });
        }
    }
}
