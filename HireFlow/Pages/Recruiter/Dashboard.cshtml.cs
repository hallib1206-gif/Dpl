using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HireFlow.Models;
using HireFlow.Services;

namespace HireFlow.Pages.Recruiter;

/// <summary>
/// Dashboard для рекрутера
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
    public List<Job> MyJobs { get; set; } = new();
    public Dictionary<string, object> Metrics { get; set; } = new();
    
    public int DraftCount { get; set; }
    public int PendingApprovalCount { get; set; }
    public int OpenJobsCount { get; set; }
    public int NeedsRevisionCount { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        // Для демонстрації використовуємо ID=1 (рекрутер Олена)
        const int currentUserId = 1;
        
        CurrentUser = await _userService.GetUserByIdAsync(currentUserId) ?? new User();
        
        if (CurrentUser.Role != UserRole.Recruiter)
        {
            return RedirectToPage("/Index");
        }

        MyJobs = await _jobService.GetRecruiterJobsAsync(currentUserId);
        Metrics = await _jobService.GetRecruiterDashboardAsync(currentUserId);

        // Підрахунок для швидкої статистики
        DraftCount = MyJobs.Count(j => j.Status == JobStatus.Draft);
        PendingApprovalCount = MyJobs.Count(j => j.Status == JobStatus.PendingApproval);
        OpenJobsCount = MyJobs.Count(j => j.Status == JobStatus.Open);
        NeedsRevisionCount = MyJobs.Count(j => j.Status == JobStatus.NeedsRevision);

        return Page();
    }
}
