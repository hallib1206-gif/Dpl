using HireFlow.Models;
using HireFlow.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HireFlow.Pages.Recruiter;

public class ViewCandidateModel : PageModel
{
    private readonly ICandidateService _candidateService;
    private readonly IJobApplicationService _applicationService;
    private readonly IJobMatchingService _jobMatchingService;
    private readonly IJobService _jobService;

    public ViewCandidateModel(
        ICandidateService candidateService,
        IJobApplicationService applicationService,
        IJobMatchingService jobMatchingService,
        IJobService jobService)
    {
        _candidateService = candidateService;
        _applicationService = applicationService;
        _jobMatchingService = jobMatchingService;
        _jobService = jobService;
    }

    public Candidate Candidate { get; set; } = null!;
    public List<JobApplication> Applications { get; set; } = new();
    public List<JobMatchResult> RecommendedJobs { get; set; } = new();
    public Dictionary<int, Job> JobsCache { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var candidate = await _candidateService.GetCandidateByIdAsync(id);
        if (candidate == null)
        {
            return NotFound();
        }

        Candidate = candidate;
        Applications = await _applicationService.GetApplicationsForCandidateAsync(id);

        // Load jobs for applications
        foreach (var app in Applications)
        {
            var job = await _jobService.GetJobByIdAsync(app.JobId);
            if (job != null)
            {
                JobsCache[app.JobId] = job;
            }
        }

        // Get recommended jobs
        RecommendedJobs = await _jobMatchingService.FindBestJobsForCandidateAsync(id, 5);

        return Page();
    }

    public async Task<IActionResult> OnPostAddToTalentPoolAsync(int id)
    {
        await _candidateService.AddToTalentPoolAsync(id);
        return RedirectToPage(new { id });
    }
}
