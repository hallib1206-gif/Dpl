namespace HireFlow.Models;

/// <summary>
/// Кандидат у системі HireFlow
/// </summary>
public class Candidate
{
    public int Id { get; set; }
    
    /// <summary>
    /// Ім'я кандидата
    /// </summary>
    public string FirstName { get; set; } = string.Empty;
    
    /// <summary>
    /// Прізвище кандидата
    /// </summary>
    public string LastName { get; set; } = string.Empty;
    
    /// <summary>
    /// Повне ім'я кандидата
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";
    
    /// <summary>
    /// Email кандидата (унікальний)
    /// </summary>
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// Телефон кандидата
    /// </summary>
    public string? Phone { get; set; }
    
    /// <summary>
    /// LinkedIn профіль URL
    /// </summary>
    public string? LinkedInUrl { get; set; }
    
    /// <summary>
    /// Поточна посада
    /// </summary>
    public string? CurrentPosition { get; set; }
    
    /// <summary>
    /// Поточна компанія
    /// </summary>
    public string? CurrentCompany { get; set; }
    
    /// <summary>
    /// Роки досвіду
    /// </summary>
    public int YearsOfExperience { get; set; }
    
    /// <summary>
    /// Навички (comma-separated або JSON)
    /// </summary>
    public string Skills { get; set; } = string.Empty;
    
    /// <summary>
    /// Очікувана зарплата
    /// </summary>
    public decimal? ExpectedSalary { get; set; }
    
    /// <summary>
    /// Валюта зарплати
    /// </summary>
    public string SalaryCurrency { get; set; } = "UAH";
    
    /// <summary>
    /// Локація кандидата
    /// </summary>
    public string? Location { get; set; }
    
    /// <summary>
    /// Джерело надходження кандидата
    /// </summary>
    public CandidateSource Source { get; set; } = CandidateSource.Website;
    
    /// <summary>
    /// UTM мітки для трекінгу джерела
    /// </summary>
    public string? UtmTags { get; set; }
    
    /// <summary>
    /// Шлях до резюме файлу
    /// </summary>
    public string? ResumeFilePath { get; set; }
    
    /// <summary>
    /// Оригінальна назва файлу резюме
    /// </summary>
    public string? ResumeFileName { get; set; }
    
    /// <summary>
    /// Додаткові нотатки про кандидата
    /// </summary>
    public string? Notes { get; set; }
    
    /// <summary>
    /// Теги для класифікації
    /// </summary>
    public string Tags { get; set; } = string.Empty;
    
    /// <summary>
    /// Чи є кандидат у Talent Pool
    /// </summary>
    public bool InTalentPool { get; set; } = false;
    
    /// <summary>
    /// Дата додавання в систему
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Дата останнього оновлення
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// ID рекрутера, який додав кандидата
    /// </summary>
    public int? AddedByRecruiterId { get; set; }
    
    /// <summary>
    /// Рекрутер, який додав кандидата
    /// </summary>
    public User? AddedByRecruiter { get; set; }
    
    /// <summary>
    /// Заявки на вакансії від цього кандидата
    /// </summary>
    public List<JobApplication> Applications { get; set; } = new();
}
