namespace HireFlow.Models;

/// <summary>
/// Заявка кандидата на вакансію
/// </summary>
public class JobApplication
{
    public int Id { get; set; }
    
    /// <summary>
    /// ID кандидата
    /// </summary>
    public int CandidateId { get; set; }
    
    /// <summary>
    /// Кандидат
    /// </summary>
    public Candidate? Candidate { get; set; }
    
    /// <summary>
    /// ID вакансії
    /// </summary>
    public int JobId { get; set; }
    
    /// <summary>
    /// Вакансія
    /// </summary>
    public Job? Job { get; set; }
    
    /// <summary>
    /// Поточний статус заявки
    /// </summary>
    public ApplicationStatus Status { get; set; } = ApplicationStatus.New;
    
    /// <summary>
    /// Процент відповідності кандидата вакансії (0-100)
    /// </summary>
    public int? MatchScore { get; set; }
    
    /// <summary>
    /// Деталі про match (які навички збіглися і т.д.)
    /// </summary>
    public string? MatchDetails { get; set; }
    
    /// <summary>
    /// Супровідний лист від кандидата
    /// </summary>
    public string? CoverLetter { get; set; }
    
    /// <summary>
    /// Нотатки рекрутера
    /// </summary>
    public string? RecruiterNotes { get; set; }
    
    /// <summary>
    /// Оцінка рекрутера (1-5)
    /// </summary>
    public int? RecruiterRating { get; set; }
    
    /// <summary>
    /// Дата подачі заявки
    /// </summary>
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Дата останнього оновлення
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Дата переходу в статус Rejected
    /// </summary>
    public DateTime? RejectedAt { get; set; }
    
    /// <summary>
    /// Причина відхилення
    /// </summary>
    public string? RejectionReason { get; set; }
    
    /// <summary>
    /// Історія зміни статусів
    /// </summary>
    public List<ApplicationStatusHistory> StatusHistory { get; set; } = new();
}
