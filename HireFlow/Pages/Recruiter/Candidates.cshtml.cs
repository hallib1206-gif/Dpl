using HireFlow.Models;
using HireFlow.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HireFlow.Pages.Recruiter;

public class CandidatesModel : PageModel
{
    private readonly ICandidateService _candidateService;
    private readonly IJobApplicationService _applicationService;

    public CandidatesModel(ICandidateService candidateService, IJobApplicationService applicationService)
    {
        _candidateService = candidateService;
        _applicationService = applicationService;
    }

    public List<Candidate> Candidates { get; set; } = new();
    public Dictionary<int, int> ApplicationCounts { get; set; } = new();
    
    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public bool ShowTalentPoolOnly { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public int? MinExperience { get; set; }

    public async Task OnGetAsync()
    {
        if (!string.IsNullOrWhiteSpace(SearchTerm) || ShowTalentPoolOnly || MinExperience.HasValue)
        {
            Candidates = await _candidateService.SearchCandidatesAsync(
                SearchTerm, 
                null, 
                MinExperience, 
                ShowTalentPoolOnly ? true : null);
        }
        else
        {
            Candidates = await _candidateService.GetAllCandidatesAsync();
        }

        // Get application counts for each candidate
        foreach (var candidate in Candidates)
        {
            var applications = await _applicationService.GetApplicationsForCandidateAsync(candidate.Id);
            ApplicationCounts[candidate.Id] = applications.Count;
        }
    }
}
