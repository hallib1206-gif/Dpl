namespace HireFlow.Models;

/// <summary>
/// Джерело надходження кандидата
/// </summary>
public enum CandidateSource
{
    /// <summary>
    /// Форма на веб-сайті
    /// </summary>
    Website,
    
    /// <summary>
    /// Email з резюме
    /// </summary>
    Email,
    
    /// <summary>
    /// LinkedIn
    /// </summary>
    LinkedIn,
    
    /// <summary>
    /// Рекомендація від співробітника
    /// </summary>
    Referral,
    
    /// <summary>
    /// Ручне додавання рекрутером
    /// </summary>
    Manual,
    
    /// <summary>
    /// Job board (Work.ua, Robota.ua і т.д.)
    /// </summary>
    JobBoard,
    
    /// <summary>
    /// Інше джерело
    /// </summary>
    Other
}
