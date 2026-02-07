namespace HireFlow.Models;

/// <summary>
/// Користувач системи HireFlow
/// </summary>
public class User
{
    public int Id { get; set; }
    
    /// <summary>
    /// Ім'я користувача
    /// </summary>
    public string FirstName { get; set; } = string.Empty;
    
    /// <summary>
    /// Прізвище користувача
    /// </summary>
    public string LastName { get; set; } = string.Empty;
    
    /// <summary>
    /// Email для зв'язку
    /// </summary>
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// Роль користувача в системі
    /// </summary>
    public UserRole Role { get; set; }
    
    /// <summary>
    /// Відділ/департамент
    /// </summary>
    public string? Department { get; set; }
    
    /// <summary>
    /// Повне ім'я користувача
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";
    
    /// <summary>
    /// Дата створення облікового запису
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Активність облікового запису
    /// </summary>
    public bool IsActive { get; set; } = true;
}
