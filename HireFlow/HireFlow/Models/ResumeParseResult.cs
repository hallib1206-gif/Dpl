namespace HireFlow.Models;

/// <summary>
/// Результат парсингу резюме
/// </summary>
public class ResumeParseResult
{
    /// <summary>
    /// Чи успішний парсинг
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// Повідомлення про помилку (якщо є)
    /// </summary>
    public string? ErrorMessage { get; set; }
    
    /// <summary>
    /// Впевненість парсингу (0-100)
    /// </summary>
    public int Confidence { get; set; }
    
    /// <summary>
    /// ПІБ кандидата
    /// </summary>
    public string? FullName { get; set; }
    
    /// <summary>
    /// Email
    /// </summary>
    public string? Email { get; set; }
    
    /// <summary>
    /// Телефон
    /// </summary>
    public string? Phone { get; set; }
    
    /// <summary>
    /// LinkedIn URL
    /// </summary>
    public string? LinkedInUrl { get; set; }
    
    /// <summary>
    /// Локація
    /// </summary>
    public string? Location { get; set; }
    
    /// <summary>
    /// Навички (розпізнані keywords)
    /// </summary>
    public List<string> Skills { get; set; } = new();
    
    /// <summary>
    /// Роки досвіду
    /// </summary>
    public int? YearsOfExperience { get; set; }
    
    /// <summary>
    /// Поточна позиція
    /// </summary>
    public string? CurrentPosition { get; set; }
    
    /// <summary>
    /// Поточна компанія
    /// </summary>
    public string? CurrentCompany { get; set; }
    
    /// <summary>
    /// Вся історія роботи (текст)
    /// </summary>
    public string? WorkHistory { get; set; }
    
    /// <summary>
    /// Освіта
    /// </summary>
    public string? Education { get; set; }
}
