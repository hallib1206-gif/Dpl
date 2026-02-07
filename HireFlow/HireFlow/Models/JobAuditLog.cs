namespace HireFlow.Models;

/// <summary>
/// Лог аудиту для відстеження історії змін вакансії
/// </summary>
public class JobAuditLog
{
    public int Id { get; set; }
    
    /// <summary>
    /// ID вакансії
    /// </summary>
    public int JobId { get; set; }
    
    /// <summary>
    /// Вакансія
    /// </summary>
    public Job? Job { get; set; }
    
    /// <summary>
    /// ID користувача, який зробив зміну
    /// </summary>
    public int UserId { get; set; }
    
    /// <summary>
    /// Користувач
    /// </summary>
    public User? User { get; set; }
    
    /// <summary>
    /// Тип дії (Created, Updated, StatusChanged, Approved, Rejected, Published)
    /// </summary>
    public string Action { get; set; } = string.Empty;
    
    /// <summary>
    /// Опис зміни
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Попереднє значення (якщо застосовно)
    /// </summary>
    public string? OldValue { get; set; }
    
    /// <summary>
    /// Нове значення
    /// </summary>
    public string? NewValue { get; set; }
    
    /// <summary>
    /// Коментар користувача
    /// </summary>
    public string? Comment { get; set; }
    
    /// <summary>
    /// Дата та час зміни
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
