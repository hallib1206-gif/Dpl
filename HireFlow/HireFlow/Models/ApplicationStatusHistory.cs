namespace HireFlow.Models;

/// <summary>
/// Історія зміни статусів заявки
/// </summary>
public class ApplicationStatusHistory
{
    public int Id { get; set; }
    
    /// <summary>
    /// ID заявки
    /// </summary>
    public int ApplicationId { get; set; }
    
    /// <summary>
    /// Заявка
    /// </summary>
    public JobApplication? Application { get; set; }
    
    /// <summary>
    /// Попередній статус
    /// </summary>
    public ApplicationStatus? FromStatus { get; set; }
    
    /// <summary>
    /// Новий статус
    /// </summary>
    public ApplicationStatus ToStatus { get; set; }
    
    /// <summary>
    /// Коментар до зміни
    /// </summary>
    public string? Comment { get; set; }
    
    /// <summary>
    /// ID користувача, який змінив статус
    /// </summary>
    public int? ChangedByUserId { get; set; }
    
    /// <summary>
    /// Користувач, який змінив статус
    /// </summary>
    public User? ChangedByUser { get; set; }
    
    /// <summary>
    /// Дата зміни
    /// </summary>
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
