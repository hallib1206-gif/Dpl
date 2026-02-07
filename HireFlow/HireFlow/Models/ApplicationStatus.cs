namespace HireFlow.Models;

/// <summary>
/// Статус заявки кандидата
/// </summary>
public enum ApplicationStatus
{
    /// <summary>
    /// Нова заявка, не переглянута
    /// </summary>
    New,
    
    /// <summary>
    /// Переглянута рекрутером
    /// </summary>
    Reviewed,
    
    /// <summary>
    /// Кандидат проходить скринінг
    /// </summary>
    Screening,
    
    /// <summary>
    /// Запрошений на інтерв'ю
    /// </summary>
    Interview,
    
    /// <summary>
    /// Технічне тестування
    /// </summary>
    TechnicalTest,
    
    /// <summary>
    /// Очікування рішення
    /// </summary>
    PendingDecision,
    
    /// <summary>
    /// Зроблено офер
    /// </summary>
    Offered,
    
    /// <summary>
    /// Офер прийнято
    /// </summary>
    OfferAccepted,
    
    /// <summary>
    /// Відхилено
    /// </summary>
    Rejected,
    
    /// <summary>
    /// Кандидат відмовився
    /// </summary>
    Withdrawn,
    
    /// <summary>
    /// Найнято
    /// </summary>
    Hired
}
