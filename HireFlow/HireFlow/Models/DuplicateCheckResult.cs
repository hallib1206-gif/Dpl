namespace HireFlow.Models;

/// <summary>
/// Результат перевірки на дубліків кандидата
/// </summary>
public class DuplicateCheckResult
{
    /// <summary>
    /// Чи знайдено дубліків
    /// </summary>
    public bool HasDuplicates => PossibleDuplicates.Any();
    
    /// <summary>
    /// Список можливих дублікатів
    /// </summary>
    public List<CandidateDuplicateInfo> PossibleDuplicates { get; set; } = new();
}

/// <summary>
/// Інформація про можливого дубліката
/// </summary>
public class CandidateDuplicateInfo
{
    /// <summary>
    /// Існуючий кандидат
    /// </summary>
    public Candidate Candidate { get; set; } = null!;
    
    /// <summary>
    /// Процент схожості (0-100)
    /// </summary>
    public int SimilarityScore { get; set; }
    
    /// <summary>
    /// Причина визначення як дубліката
    /// </summary>
    public string MatchReason { get; set; } = string.Empty;
    
    /// <summary>
    /// Чи точний збіг (100%)
    /// </summary>
    public bool IsExactMatch { get; set; }
}
