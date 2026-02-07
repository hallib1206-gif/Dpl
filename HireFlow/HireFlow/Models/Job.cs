namespace HireFlow.Models;

/// <summary>
/// Вакансія в системі HireFlow
/// </summary>
public class Job
{
    public int Id { get; set; }
    
    /// <summary>
    /// Назва посади
    /// </summary>
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Опис обов'язків
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Вимоги до кандидата
    /// </summary>
    public string Requirements { get; set; } = string.Empty;
    
    /// <summary>
    /// Технічний стек (розділений комами)
    /// </summary>
    public string TechnicalStack { get; set; } = string.Empty;
    
    /// <summary>
    /// Мінімальна зарплата
    /// </summary>
    public decimal? SalaryMin { get; set; }
    
    /// <summary>
    /// Максимальна зарплата
    /// </summary>
    public decimal? SalaryMax { get; set; }
    
    /// <summary>
    /// Валюта зарплати
    /// </summary>
    public string SalaryCurrency { get; set; } = "UAH";
    
    /// <summary>
    /// Відділ/департамент
    /// </summary>
    public string Department { get; set; } = string.Empty;
    
    /// <summary>
    /// Локація
    /// </summary>
    public string Location { get; set; } = string.Empty;
    
    /// <summary>
    /// Тип зайнятості (Full-time, Part-time, Contract)
    /// </summary>
    public string EmploymentType { get; set; } = "Full-time";
    
    /// <summary>
    /// Пріоритет вакансії
    /// </summary>
    public JobPriority Priority { get; set; } = JobPriority.Medium;
    
    /// <summary>
    /// Поточний статус вакансії
    /// </summary>
    public JobStatus Status { get; set; } = JobStatus.Draft;
    
    /// <summary>
    /// ID рекрутера, який створив вакансію
    /// </summary>
    public int RecruiterId { get; set; }
    
    /// <summary>
    /// Рекрутер, відповідальний за вакансію
    /// </summary>
    public User? Recruiter { get; set; }
    
    /// <summary>
    /// ID Hiring Manager'а
    /// </summary>
    public int HiringManagerId { get; set; }
    
    /// <summary>
    /// Hiring Manager, який погоджує вакансію
    /// </summary>
    public User? HiringManager { get; set; }
    
    /// <summary>
    /// Дата створення вакансії
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Дата останнього оновлення
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Дата публікації
    /// </summary>
    public DateTime? PublishedAt { get; set; }
    
    /// <summary>
    /// Дата закриття вакансії
    /// </summary>
    public DateTime? ClosedAt { get; set; }
    
    /// <summary>
    /// Коментар від Hiring Manager при погодженні/відхиленні
    /// </summary>
    public string? ApprovalComment { get; set; }
    
    /// <summary>
    /// Кількість аплікантів
    /// </summary>
    public int ApplicantCount { get; set; } = 0;
    
    /// <summary>
    /// Історія змін та коментарів
    /// </summary>
    public List<JobAuditLog> AuditLogs { get; set; } = new();
}
