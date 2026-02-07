using HireFlow.Models;

namespace HireFlow.Services;

/// <summary>
/// Сервіс для smart matching кандидатів з вакансіями
/// </summary>
public interface IJobMatchingService
{
    /// <summary>
    /// Знайти топ N найкращих вакансій для кандидата
    /// </summary>
    /// <param name="candidateId">ID кандидата</param>
    /// <param name="topN">Кількість вакансій для повернення</param>
    /// <returns>Список вакансій з оцінкою відповідності</returns>
    Task<List<JobMatchResult>> FindBestJobsForCandidateAsync(int candidateId, int topN = 3);
    
    /// <summary>
    /// Знайти найкращих кандидатів для вакансії
    /// </summary>
    /// <param name="jobId">ID вакансії</param>
    /// <param name="topN">Кількість кандидатів для повернення</param>
    /// <returns>Список кандидатів з оцінкою відповідності</returns>
    Task<List<(Candidate Candidate, int MatchScore)>> FindBestCandidatesForJobAsync(int jobId, int topN = 10);
    
    /// <summary>
    /// Розрахувати відповідність кандидата вакансії
    /// </summary>
    /// <param name="candidateId">ID кандидата</param>
    /// <param name="jobId">ID вакансії</param>
    /// <returns>Результат matching</returns>
    Task<JobMatchResult> CalculateMatchScoreAsync(int candidateId, int jobId);
    
    /// <summary>
    /// Отримати автоматичні рекомендації вакансій для кандидатів з Talent Pool
    /// </summary>
    /// <param name="jobId">ID нової вакансії</param>
    /// <returns>Список кандидатів з Talent Pool, які підходять</returns>
    Task<List<(Candidate Candidate, int MatchScore)>> GetTalentPoolRecommendationsAsync(int jobId);
}
