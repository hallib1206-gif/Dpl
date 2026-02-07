namespace HireFlow.Models;

/// <summary>
/// Результат smart matching вакансії з кандидатом
/// </summary>
public class JobMatchResult
{
    /// <summary>
    /// Вакансія
    /// </summary>
    public Job Job { get; set; } = null!;
    
    /// <summary>
    /// Процент відповідності (0-100)
    /// </summary>
    public int MatchScore { get; set; }
    
    /// <summary>
    /// Навички, які збігаються
    /// </summary>
    public List<string> MatchingSkills { get; set; } = new();
    
    /// <summary>
    /// Навички, яких не вистачає
    /// </summary>
    public List<string> MissingSkills { get; set; } = new();
    
    /// <summary>
    /// Чи відповідає досвід
    /// </summary>
    public bool ExperienceMatch { get; set; }
    
    /// <summary>
    /// Чи відповідає зарплатне очікування
    /// </summary>
    public bool SalaryMatch { get; set; }
    
    /// <summary>
    /// Деталі про match
    /// </summary>
    public string MatchDetails { get; set; } = string.Empty;
    
    /// <summary>
    /// Рекомендація (Highly Recommended, Recommended, Consider, Not Recommended)
    /// </summary>
    public string Recommendation { get; set; } = string.Empty;
}
