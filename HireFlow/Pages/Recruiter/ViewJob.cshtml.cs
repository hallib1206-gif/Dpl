using HireFlow.Models;
using HireFlow.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HireFlow.Pages.Recruiter;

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

        Job = job;
        return Page();
    }

    public async Task<IActionResult> OnPostSubmitForApprovalAsync(int id)
    {
        try
        {
            CurrentUser = await _userService.GetUserByIdAsync(1);
            await _jobService.SubmitForApprovalAsync(id, CurrentUser.Id);
            TempData["SuccessMessage"] = "Вакансію відправлено на погодження Hiring Manager";
            return RedirectToPage("/Recruiter/Dashboard");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Помилка: {ex.Message}";
            return RedirectToPage(new { id });
        }
    }

    public async Task<IActionResult> OnPostPutOnHoldAsync(int id, string? reason)
    {
        try
        {
            CurrentUser = await _userService.GetUserByIdAsync(1);
            await _jobService.PutOnHoldAsync(id, CurrentUser.Id, reason);
            TempData["SuccessMessage"] = "Пошук по вакансії призупинено";
            return RedirectToPage(new { id });
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Помилка: {ex.Message}";
            return RedirectToPage(new { id });
        }
    }

    public async Task<IActionResult> OnPostReopenAsync(int id)
    {
        try
        {
            CurrentUser = await _userService.GetUserByIdAsync(1);
            await _jobService.ReopenJobAsync(id, CurrentUser.Id);
            TempData["SuccessMessage"] = "Пошук по вакансії відновлено";
            return RedirectToPage(new { id });
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Помилка: {ex.Message}";
            return RedirectToPage(new { id });
        }
    }

    public async Task<IActionResult> OnPostCloseAsHiredAsync(int id)
    {
        try
        {
            CurrentUser = await _userService.GetUserByIdAsync(1);
            await _jobService.CloseJobAsync(id, CurrentUser.Id, JobStatus.Hired, "Позицію успішно закрито - кандидат найнятий");
            TempData["SuccessMessage"] = "Вакансію закрито - кандидата найнято";
            return RedirectToPage("/Recruiter/Dashboard");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Помилка: {ex.Message}";
            return RedirectToPage(new { id });
        }
    }

    public async Task<IActionResult> OnPostCloseAsCancelledAsync(int id)
    {
        try
        {
            CurrentUser = await _userService.GetUserByIdAsync(1);
            await _jobService.CloseJobAsync(id, CurrentUser.Id, JobStatus.Cancelled, "Вакансію скасовано");
            TempData["SuccessMessage"] = "Вакансію скасовано";
            return RedirectToPage("/Recruiter/Dashboard");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Помилка: {ex.Message}";
            return RedirectToPage(new { id });
        }
    }
}
