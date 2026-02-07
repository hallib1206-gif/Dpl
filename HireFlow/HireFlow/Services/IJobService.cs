using HireFlow.Models;

namespace HireFlow.Services;

/// <summary>
/// Інтерфейс для роботи з вакансіями
/// </summary>
public interface IJobService
{
    // Загальні операції
    Task<Job?> GetJobByIdAsync(int jobId);
    Task<List<Job>> GetAllJobsAsync();
    
    // Операції рекрутера
    Task<Job> CreateJobAsync(Job job, int recruiterId);
    Task<Job> UpdateJobAsync(Job job, int userId);
    Task<Job> SubmitForApprovalAsync(int jobId, int recruiterId);
    Task<Job> PublishJobAsync(int jobId, int recruiterId);
    Task<List<Job>> GetRecruiterJobsAsync(int recruiterId);
    
    // Операції Hiring Manager
    Task<Job> ApproveJobAsync(int jobId, int hiringManagerId, string? comment);
    Task<Job> RejectJobAsync(int jobId, int hiringManagerId, string comment);
    Task<Job> RequestRevisionAsync(int jobId, int hiringManagerId, string comment);
    Task<List<Job>> GetJobsForApprovalAsync(int hiringManagerId);
    Task<List<Job>> GetHiringManagerJobsAsync(int hiringManagerId);
    
    // Управління статусом
    Task<Job> CloseJobAsync(int jobId, int userId, JobStatus closureStatus, string? comment);
    Task<Job> PutOnHoldAsync(int jobId, int userId, string? reason);
    Task<Job> ReopenJobAsync(int jobId, int userId);
    
    // Аналітика
    Task<Dictionary<string, object>> GetJobMetricsAsync(int jobId);
    Task<Dictionary<string, object>> GetRecruiterDashboardAsync(int recruiterId);
    Task<Dictionary<string, object>> GetHiringManagerDashboardAsync(int hiringManagerId);
}
