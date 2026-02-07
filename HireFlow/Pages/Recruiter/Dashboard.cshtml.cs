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
    private readonly ICandidateService _candidateService;
    private readonly IJobApplicationService _applicationService;

    public DashboardModel(
        IJobService jobService, 
        IUserService userService,
        ICandidateService candidateService,
        IJobApplicationService applicationService)
    {
        _jobService = jobService;
        _userService = userService;
        _candidateService = candidateService;
        _applicationService = applicationService;
    }

    public User CurrentUser { get; set; } = null!;
    public List<Job> MyJobs { get; set; } = new();
    public Dictionary<string, object> Metrics { get; set; } = new();
    
    // Job metrics
    public int DraftCount { get; set; }
    public int PendingApprovalCount { get; set; }
    public int OpenJobsCount { get; set; }
    public int NeedsRevisionCount { get; set; }

    // NEW: Candidate metrics
    public int TotalCandidates { get; set; }
    public int NewCandidatesThisMonth { get; set; }
    public int TalentPoolCount { get; set; }
    public int TotalApplications { get; set; }
    public int NewApplicationsToday { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        // Для прикладу використовується ID=1 (перший рекрутер)
        const int currentUserId = 1;
        
        CurrentUser = await _userService.GetUserByIdAsync(currentUserId) ?? new User();
        
        if (CurrentUser.Role != UserRole.Recruiter)
        {
            return RedirectToPage("/Index");
        }

        MyJobs = await _jobService.GetRecruiterJobsAsync(currentUserId);
        Metrics = await _jobService.GetRecruiterDashboardAsync(currentUserId);

        // Підрахунок для вакансій
        DraftCount = MyJobs.Count(j => j.Status == JobStatus.Draft);
        PendingApprovalCount = MyJobs.Count(j => j.Status == JobStatus.PendingApproval);
        OpenJobsCount = MyJobs.Count(j => j.Status == JobStatus.Open);
        NeedsRevisionCount = MyJobs.Count(j => j.Status == JobStatus.NeedsRevision);

        // NEW: Підрахунок для кандидатів
        var allCandidates = await _candidateService.GetAllCandidatesAsync();
        TotalCandidates = allCandidates.Count;
        NewCandidatesThisMonth = allCandidates.Count(c => c.CreatedAt >= DateTime.UtcNow.AddDays(-30));
        TalentPoolCount = allCandidates.Count(c => c.InTalentPool);

        // NEW: Підрахунок для заявок
        var allApplications = await _applicationService.GetAllApplicationsAsync();
        TotalApplications = allApplications.Count;
        NewApplicationsToday = allApplications.Count(a => a.AppliedAt >= DateTime.UtcNow.Date);

        return Page();
    }
}
