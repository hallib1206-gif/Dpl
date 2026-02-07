namespace HireFlow.Models;

/// <summary>
/// Ролі користувачів у системі HireFlow
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Рекрутер - відповідає за створення вакансій, пошук кандидатів
    /// </summary>
    Recruiter,
    
    /// <summary>
    /// Менеджер по найму - погоджує вакансії, проводить інтерв'ю
    /// </summary>
    HiringManager,
    
    /// <summary>
    /// Адміністратор системи
    /// </summary>
    Admin
}
