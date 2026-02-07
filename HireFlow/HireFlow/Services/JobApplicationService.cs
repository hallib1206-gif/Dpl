using HireFlow.Models;

namespace HireFlow.Services;

/// <summary>
/// Сервіс для роботи з заявками кандидатів
/// </summary>
public class JobApplicationService : IJobApplicationService
{
    private readonly List<JobApplication> _applications = new();
    private readonly List<ApplicationStatusHistory> _history = new();
    private readonly ICandidateService _candidateService;
    private readonly IJobService _jobService;
    private int _nextApplicationId = 1;
    private int _nextHistoryId = 1;

    public JobApplicationService(ICandidateService candidateService, IJobService jobService)
    {
        _candidateService = candidateService;
        _jobService = jobService;
    }

    public Task<List<JobApplication>> GetAllApplicationsAsync()
    {
        return Task.FromResult(_applications.ToList());
    }

    public Task<JobApplication?> GetApplicationByIdAsync(int id)
    {
        var application = _applications.FirstOrDefault(a => a.Id == id);
        return Task.FromResult(application);
    }

    public Task<List<JobApplication>> GetApplicationsForJobAsync(int jobId)
    {
        var applications = _applications.Where(a => a.JobId == jobId).ToList();
        return Task.FromResult(applications);
    }

    public Task<List<JobApplication>> GetApplicationsForCandidateAsync(int candidateId)
    {
        var applications = _applications.Where(a => a.CandidateId == candidateId).ToList();
        return Task.FromResult(applications);
    }

    public async Task<JobApplication> CreateApplicationAsync(JobApplication application)
    {
        application.Id = _nextApplicationId++;
        application.AppliedAt = DateTime.UtcNow;
        application.UpdatedAt = DateTime.UtcNow;
        application.Status = ApplicationStatus.New;
        
        _applications.Add(application);

        // Add initial status history
        var history = new ApplicationStatusHistory
        {
            Id = _nextHistoryId++,
            ApplicationId = application.Id,
            FromStatus = null,
            ToStatus = ApplicationStatus.New,
            Comment = "Application created",
            ChangedAt = DateTime.UtcNow
        };
        _history.Add(history);
        application.StatusHistory.Add(history);

        // Update job applicant count
        var job = await _jobService.GetJobByIdAsync(application.JobId);
        if (job != null)
        {
            job.ApplicantCount++;
            // Pass userId = 0 for system updates
            await _jobService.UpdateJobAsync(job, 0);
        }

        return application;
    }

    public Task<JobApplication> UpdateApplicationStatusAsync(int applicationId, ApplicationStatus newStatus, string? comment = null, int? userId = null)
    {
        var application = _applications.FirstOrDefault(a => a.Id == applicationId);
        if (application == null)
        {
            throw new InvalidOperationException($"Application with ID {applicationId} not found");
        }

        var oldStatus = application.Status;
        application.Status = newStatus;
        application.UpdatedAt = DateTime.UtcNow;

        // Add to history
        var history = new ApplicationStatusHistory
        {
            Id = _nextHistoryId++,
            ApplicationId = applicationId,
            FromStatus = oldStatus,
            ToStatus = newStatus,
            Comment = comment,
            ChangedByUserId = userId,
            ChangedAt = DateTime.UtcNow
        };
        _history.Add(history);
        application.StatusHistory.Add(history);

        // Set rejection date if rejected
        if (newStatus == ApplicationStatus.Rejected || newStatus == ApplicationStatus.Withdrawn)
        {
            application.RejectedAt = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(comment))
            {
                application.RejectionReason = comment;
            }
        }

        return Task.FromResult(application);
    }

    public Task<JobApplication> UpdateApplicationAsync(JobApplication application)
    {
        var existing = _applications.FirstOrDefault(a => a.Id == application.Id);
        if (existing == null)
        {
            throw new InvalidOperationException($"Application with ID {application.Id} not found");
        }

        existing.MatchScore = application.MatchScore;
        existing.MatchDetails = application.MatchDetails;
        existing.CoverLetter = application.CoverLetter;
        existing.RecruiterNotes = application.RecruiterNotes;
        existing.RecruiterRating = application.RecruiterRating;
        existing.UpdatedAt = DateTime.UtcNow;

        return Task.FromResult(existing);
    }

    public async Task<bool> DeleteApplicationAsync(int id)
    {
        var application = _applications.FirstOrDefault(a => a.Id == id);
        if (application == null)
        {
            return false;
        }

        // Update job applicant count
        var job = await _jobService.GetJobByIdAsync(application.JobId);
        if (job != null && job.ApplicantCount > 0)
        {
            job.ApplicantCount--;
            // Pass userId = 0 for system updates
            await _jobService.UpdateJobAsync(job, 0);
        }

        _applications.Remove(application);
        
        // Remove history
        var historyToRemove = _history.Where(h => h.ApplicationId == id).ToList();
        foreach (var h in historyToRemove)
        {
            _history.Remove(h);
        }

        return true;
    }

    public Task<List<ApplicationStatusHistory>> GetApplicationHistoryAsync(int applicationId)
    {
        var history = _history
            .Where(h => h.ApplicationId == applicationId)
            .OrderBy(h => h.ChangedAt)
            .ToList();
        
        return Task.FromResult(history);
    }

    public Task<List<JobApplication>> GetApplicationsByStatusAsync(ApplicationStatus status)
    {
        var applications = _applications.Where(a => a.Status == status).ToList();
        return Task.FromResult(applications);
    }

    public Task<Dictionary<ApplicationStatus, int>> GetApplicationStatisticsForJobAsync(int jobId)
    {
        var stats = _applications
            .Where(a => a.JobId == jobId)
            .GroupBy(a => a.Status)
            .ToDictionary(g => g.Key, g => g.Count());

        // Ensure all statuses are present
        foreach (ApplicationStatus status in Enum.GetValues(typeof(ApplicationStatus)))
        {
            if (!stats.ContainsKey(status))
            {
                stats[status] = 0;
            }
        }

        return Task.FromResult(stats);
    }
}
