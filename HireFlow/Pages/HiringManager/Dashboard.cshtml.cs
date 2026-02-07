using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HireFlow.Models;
using HireFlow.Services;

namespace HireFlow.Pages.HiringManager;

/// <summary>
/// Dashboard для Hiring Manager
/// </summary>
public class DashboardModel : PageModel
{
    private readonly IJobService _jobService;
    private readonly IUserService _userService;

    public DashboardModel(IJobService jobService, IUserService userService)
    {
        _jobService = jobService;
        _userService = userService;
    }

    public User CurrentUser { get; set; } = null!;
    public List<Job> JobsForApproval { get; set; } = new();
    public List<Job> AllMyJobs { get; set; } = new();
    public Dictionary<string, object> Metrics { get; set; } = new();
    
    public int PendingApprovalCount { get; set; }
    public int ApprovedJobsCount { get; set; }
    public int OnHoldJobsCount { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        // Для демонстрації використовуємо ID=2 (Hiring Manager Андрій)
        const int currentUserId = 2;
        
        CurrentUser = await _userService.GetUserByIdAsync(currentUserId) ?? new User();
        
        if (CurrentUser.Role != UserRole.HiringManager)
        {
            return RedirectToPage("/Index");
        }

        JobsForApproval = await _jobService.GetJobsForApprovalAsync(currentUserId);
        AllMyJobs = await _jobService.GetHiringManagerJobsAsync(currentUserId);
        Metrics = await _jobService.GetHiringManagerDashboardAsync(currentUserId);

        // Підрахунок для швидкої статистики
        PendingApprovalCount = JobsForApproval.Count;
        ApprovedJobsCount = AllMyJobs.Count(j => j.Status == JobStatus.Open);
        OnHoldJobsCount = AllMyJobs.Count(j => j.Status == JobStatus.OnHold);

        return Page();
    }
}
