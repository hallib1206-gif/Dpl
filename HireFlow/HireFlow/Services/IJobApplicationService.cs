using HireFlow.Models;

namespace HireFlow.Services;

/// <summary>
/// Сервіс для роботи з заявками кандидатів
/// </summary>
public interface IJobApplicationService
{
    /// <summary>
    /// Отримати всі заявки
    /// </summary>
    Task<List<JobApplication>> GetAllApplicationsAsync();
    
    /// <summary>
    /// Отримати заявку за ID
    /// </summary>
    Task<JobApplication?> GetApplicationByIdAsync(int id);
    
    /// <summary>
    /// Отримати заявки для вакансії
    /// </summary>
    Task<List<JobApplication>> GetApplicationsForJobAsync(int jobId);
    
    /// <summary>
    /// Отримати заявки кандидата
    /// </summary>
    Task<List<JobApplication>> GetApplicationsForCandidateAsync(int candidateId);
    
    /// <summary>
    /// Створити нову заявку
    /// </summary>
    Task<JobApplication> CreateApplicationAsync(JobApplication application);
    
    /// <summary>
    /// Оновити статус заявки
    /// </summary>
    Task<JobApplication> UpdateApplicationStatusAsync(int applicationId, ApplicationStatus newStatus, string? comment = null, int? userId = null);
    
    /// <summary>
    /// Оновити заявку
    /// </summary>
    Task<JobApplication> UpdateApplicationAsync(JobApplication application);
    
    /// <summary>
    /// Видалити заявку
    /// </summary>
    Task<bool> DeleteApplicationAsync(int id);
    
    /// <summary>
    /// Отримати історію статусів заявки
    /// </summary>
    Task<List<ApplicationStatusHistory>> GetApplicationHistoryAsync(int applicationId);
    
    /// <summary>
    /// Фільтрація заявок за статусом
    /// </summary>
    Task<List<JobApplication>> GetApplicationsByStatusAsync(ApplicationStatus status);
    
    /// <summary>
    /// Отримати статистику по заявках для вакансії
    /// </summary>
    Task<Dictionary<ApplicationStatus, int>> GetApplicationStatisticsForJobAsync(int jobId);
}
