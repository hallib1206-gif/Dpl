using HireFlow.Models;

namespace HireFlow.Services;

/// <summary>
/// Сервіс для роботи з кандидатами
/// </summary>
public interface ICandidateService
{
    /// <summary>
    /// Отримати всіх кандидатів
    /// </summary>
    Task<List<Candidate>> GetAllCandidatesAsync();
    
    /// <summary>
    /// Отримати кандидата за ID
    /// </summary>
    Task<Candidate?> GetCandidateByIdAsync(int id);
    
    /// <summary>
    /// Отримати кандидата за email
    /// </summary>
    Task<Candidate?> GetCandidateByEmailAsync(string email);
    
    /// <summary>
    /// Створити нового кандидата
    /// </summary>
    Task<Candidate> CreateCandidateAsync(Candidate candidate);
    
    /// <summary>
    /// Оновити дані кандидата
    /// </summary>
    Task<Candidate> UpdateCandidateAsync(Candidate candidate);
    
    /// <summary>
    /// Видалити кандидата
    /// </summary>
    Task<bool> DeleteCandidateAsync(int id);
    
    /// <summary>
    /// Перевірити на дубліків
    /// </summary>
    Task<DuplicateCheckResult> CheckDuplicatesAsync(string email, string? fullName = null, string? phone = null, string? linkedInUrl = null);
    
    /// <summary>
    /// Об'єднати профілі кандидатів (merge)
    /// </summary>
    Task<Candidate> MergeCandidatesAsync(int primaryCandidateId, int duplicateCandidateId);
    
    /// <summary>
    /// Пошук кандидатів за критеріями
    /// </summary>
    Task<List<Candidate>> SearchCandidatesAsync(string? searchTerm = null, List<string>? skills = null, int? minExperience = null, bool? inTalentPool = null);
    
    /// <summary>
    /// Додати кандидата в Talent Pool
    /// </summary>
    Task<bool> AddToTalentPoolAsync(int candidateId);
    
    /// <summary>
    /// Отримати кандидатів з Talent Pool
    /// </summary>
    Task<List<Candidate>> GetTalentPoolCandidatesAsync();
}
