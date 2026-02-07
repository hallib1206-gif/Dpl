using HireFlow.Models;
using System.Text.RegularExpressions;

namespace HireFlow.Services;

/// <summary>
/// Сервіс для smart matching кандидатів з вакансіями
/// </summary>
public class JobMatchingService : IJobMatchingService
{
    private readonly ICandidateService _candidateService;
    private readonly IJobService _jobService;
    private readonly IJobApplicationService _applicationService;

    public JobMatchingService(
        ICandidateService candidateService, 
        IJobService jobService,
        IJobApplicationService applicationService)
    {
        _candidateService = candidateService;
        _jobService = jobService;
        _applicationService = applicationService;
    }

    public async Task<List<JobMatchResult>> FindBestJobsForCandidateAsync(int candidateId, int topN = 3)
    {
        var candidate = await _candidateService.GetCandidateByIdAsync(candidateId);
        if (candidate == null)
        {
            return new List<JobMatchResult>();
        }

        var jobs = await _jobService.GetAllJobsAsync();
        var openJobs = jobs.Where(j => j.Status == JobStatus.Open).ToList();

        var matchResults = new List<JobMatchResult>();

        foreach (var job in openJobs)
        {
            var matchResult = await CalculateMatchScoreAsync(candidateId, job.Id);
            matchResults.Add(matchResult);
        }

        return matchResults
            .OrderByDescending(m => m.MatchScore)
            .Take(topN)
            .ToList();
    }

    public async Task<List<(Candidate Candidate, int MatchScore)>> FindBestCandidatesForJobAsync(int jobId, int topN = 10)
    {
        var job = await _jobService.GetJobByIdAsync(jobId);
        if (job == null)
        {
            return new List<(Candidate, int)>();
        }

        var candidates = await _candidateService.GetAllCandidatesAsync();
        var results = new List<(Candidate Candidate, int MatchScore)>();

        foreach (var candidate in candidates)
        {
            var matchResult = await CalculateMatchScoreAsync(candidate.Id, jobId);
            results.Add((candidate, matchResult.MatchScore));
        }

        return results
            .OrderByDescending(r => r.MatchScore)
            .Take(topN)
            .ToList();
    }

    public async Task<JobMatchResult> CalculateMatchScoreAsync(int candidateId, int jobId)
    {
        var candidate = await _candidateService.GetCandidateByIdAsync(candidateId);
        var job = await _jobService.GetJobByIdAsync(jobId);

        if (candidate == null || job == null)
        {
            throw new InvalidOperationException("Candidate or Job not found");
        }

        var result = new JobMatchResult
        {
            Job = job
        };

        // Parse skills
        var candidateSkills = ParseSkills(candidate.Skills);
        var jobSkills = ParseSkills($"{job.TechnicalStack} {job.Requirements}");

        // Calculate skill match
        var matchingSkills = candidateSkills.Intersect(jobSkills, StringComparer.OrdinalIgnoreCase).ToList();
        var missingSkills = jobSkills.Except(candidateSkills, StringComparer.OrdinalIgnoreCase).ToList();

        result.MatchingSkills = matchingSkills;
        result.MissingSkills = missingSkills;

        int skillScore = 0;
        if (jobSkills.Any())
        {
            skillScore = (int)((double)matchingSkills.Count / jobSkills.Count * 60); // 60% вага для навичок
        }

        // Experience match
        int experienceScore = CalculateExperienceScore(candidate.YearsOfExperience, job);
        result.ExperienceMatch = experienceScore > 15; // порогове значення

        // Salary match
        int salaryScore = CalculateSalaryScore(candidate, job);
        result.SalaryMatch = salaryScore > 15; // порогове значення

        // Location match (bonus points)
        int locationScore = 0;
        if (!string.IsNullOrWhiteSpace(candidate.Location) && 
            !string.IsNullOrWhiteSpace(job.Location) &&
            candidate.Location.Contains(job.Location, StringComparison.OrdinalIgnoreCase))
        {
            locationScore = 5;
        }

        // Calculate total score
        result.MatchScore = Math.Min(100, skillScore + experienceScore + salaryScore + locationScore);

        // Generate recommendation
        if (result.MatchScore >= 90)
            result.Recommendation = "Highly Recommended";
        else if (result.MatchScore >= 75)
            result.Recommendation = "Recommended";
        else if (result.MatchScore >= 60)
            result.Recommendation = "Consider";
        else
            result.Recommendation = "Not Recommended";

        // Generate match details
        var details = new List<string>();
        details.Add($"Skills match: {matchingSkills.Count}/{jobSkills.Count} required skills");
        
        if (result.ExperienceMatch)
            details.Add("? Experience level matches requirements");
        else
            details.Add("? Experience level may not fully match");

        if (result.SalaryMatch)
            details.Add("? Salary expectations align");
        else
            details.Add("? Salary expectations may not align");

        if (matchingSkills.Any())
            details.Add($"Matching skills: {string.Join(", ", matchingSkills.Take(5))}");
        
        if (missingSkills.Any())
            details.Add($"Missing skills: {string.Join(", ", missingSkills.Take(5))}");

        result.MatchDetails = string.Join("\n", details);

        return result;
    }

    public async Task<List<(Candidate Candidate, int MatchScore)>> GetTalentPoolRecommendationsAsync(int jobId)
    {
        var job = await _jobService.GetJobByIdAsync(jobId);
        if (job == null)
        {
            return new List<(Candidate, int)>();
        }

        var talentPoolCandidates = await _candidateService.GetTalentPoolCandidatesAsync();
        var results = new List<(Candidate Candidate, int MatchScore)>();

        foreach (var candidate in talentPoolCandidates)
        {
            // Check if candidate already applied for this job
            var existingApplications = await _applicationService.GetApplicationsForCandidateAsync(candidate.Id);
            if (existingApplications.Any(a => a.JobId == jobId))
            {
                continue; // Skip candidates who already applied
            }

            var matchResult = await CalculateMatchScoreAsync(candidate.Id, jobId);
            
            // Only recommend if match score is above threshold
            if (matchResult.MatchScore >= 60)
            {
                results.Add((candidate, matchResult.MatchScore));
            }
        }

        return results
            .OrderByDescending(r => r.MatchScore)
            .ToList();
    }

    // Helper methods
    private List<string> ParseSkills(string skillsText)
    {
        if (string.IsNullOrWhiteSpace(skillsText))
            return new List<string>();

        // Split by common delimiters and clean up
        var delimiters = new[] { ',', ';', '|', '\n' };
        var skills = skillsText
            .Split(delimiters, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => !string.IsNullOrWhiteSpace(s) && s.Length > 1)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        // Also extract technology keywords from text
        var techKeywords = ExtractTechKeywords(skillsText);
        skills.AddRange(techKeywords);

        return skills.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    private List<string> ExtractTechKeywords(string text)
    {
        // Common technology keywords
        var keywords = new List<string>
        {
            "C#", ".NET", "ASP.NET", "Azure", "SQL", "NoSQL", "MongoDB", "PostgreSQL",
            "JavaScript", "TypeScript", "React", "Angular", "Vue", "Node.js",
            "Python", "Java", "Kotlin", "Swift", "Go", "Rust",
            "Docker", "Kubernetes", "CI/CD", "DevOps", "Agile", "Scrum",
            "REST", "API", "GraphQL", "Microservices", "Cloud"
        };

        return keywords
            .Where(k => text.Contains(k, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private int CalculateExperienceScore(int candidateExperience, Job job)
    {
        // Extract experience requirements from job description/requirements
        var requiredExperience = ExtractRequiredExperience(job.Requirements);

        if (requiredExperience == 0)
        {
            // If no experience specified, give moderate score based on candidate experience
            return Math.Min(25, candidateExperience * 3);
        }

        // Calculate score based on how well candidate experience matches requirements
        int experienceDiff = Math.Abs(candidateExperience - requiredExperience);

        if (candidateExperience >= requiredExperience)
        {
            // Candidate has equal or more experience
            if (experienceDiff <= 1)
                return 25; // Perfect match
            else if (experienceDiff <= 3)
                return 20; // Good match
            else
                return 15; // Overqualified
        }
        else
        {
            // Candidate has less experience
            if (experienceDiff == 1)
                return 18; // Close enough
            else if (experienceDiff == 2)
                return 12; // Might work
            else
                return 5; // Underqualified
        }
    }

    private int ExtractRequiredExperience(string requirements)
    {
        if (string.IsNullOrWhiteSpace(requirements))
            return 0;

        // Try to find patterns like "3+ years", "5 years", "3-5 years"
        var patterns = new[]
        {
            @"(\d+)\+?\s*(?:years?|років|роки)",
            @"(\d+)\s*-\s*\d+\s*(?:years?|років|роки)"
        };

        foreach (var pattern in patterns)
        {
            var match = Regex.Match(requirements, pattern, RegexOptions.IgnoreCase);
            if (match.Success && int.TryParse(match.Groups[1].Value, out int years))
            {
                return years;
            }
        }

        return 0;
    }

    private int CalculateSalaryScore(Candidate candidate, Job job)
    {
        if (!candidate.ExpectedSalary.HasValue || !job.SalaryMin.HasValue)
        {
            return 10; // Neutral score if salary info is missing
        }

        // Normalize currencies (simplified - in real app, use exchange rates)
        decimal candidateExpectation = candidate.ExpectedSalary.Value;
        decimal jobMin = job.SalaryMin.Value;
        decimal jobMax = job.SalaryMax ?? jobMin * 1.3m;

        if (candidateExpectation <= jobMax)
        {
            if (candidateExpectation >= jobMin && candidateExpectation <= jobMax)
                return 20; // Perfect match
            else if (candidateExpectation < jobMin)
                return 18; // Candidate expects less (good for company)
            else
                return 10; // Slightly above max
        }
        else
        {
            decimal overage = (candidateExpectation - jobMax) / jobMax;
            if (overage <= 0.1m) // 10% over
                return 12;
            else if (overage <= 0.2m) // 20% over
                return 8;
            else
                return 3; // Too expensive
        }
    }
}
