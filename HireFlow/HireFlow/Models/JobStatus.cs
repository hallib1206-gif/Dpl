namespace HireFlow.Models;

/// <summary>
/// Статус вакансії в системі
/// </summary>
public enum JobStatus
{
    /// <summary>
    /// Чернетка - створена, але не відправлена на погодження
    /// </summary>
    Draft,
    
    /// <summary>
    /// Очікує погодження від Hiring Manager
    /// </summary>
    PendingApproval,
    
    /// <summary>
    /// Погоджена та опублікована
    /// </summary>
    Open,
    
    /// <summary>
    /// Пошук призупинено
    /// </summary>
    OnHold,
    
    /// <summary>
    /// Позиція заповнена
    /// </summary>
    Hired,
    
    /// <summary>
    /// Вакансія скасована
    /// </summary>
    Cancelled,
    
    /// <summary>
    /// Повернута на доопрацювання
    /// </summary>
    NeedsRevision
}
