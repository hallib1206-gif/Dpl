using HireFlow.Models;

namespace HireFlow.Services;

/// <summary>
/// Сервіс для парсингу резюме
/// </summary>
public interface IResumeParserService
{
    /// <summary>
    /// Парсити резюме з файлу (PDF, DOCX)
    /// </summary>
    /// <param name="filePath">Шлях до файлу резюме</param>
    /// <returns>Результат парсингу</returns>
    Task<ResumeParseResult> ParseResumeAsync(string filePath);
    
    /// <summary>
    /// Парсити резюме з тексту
    /// </summary>
    /// <param name="resumeText">Текст резюме</param>
    /// <returns>Результат парсингу</returns>
    Task<ResumeParseResult> ParseResumeTextAsync(string resumeText);
    
    /// <summary>
    /// Витягнути текст з PDF
    /// </summary>
    Task<string> ExtractTextFromPdfAsync(string filePath);
    
    /// <summary>
    /// Витягнути текст з DOCX
    /// </summary>
    Task<string> ExtractTextFromDocxAsync(string filePath);
}
