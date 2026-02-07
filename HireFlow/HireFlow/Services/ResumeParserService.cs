using HireFlow.Models;
using System.Text.RegularExpressions;

namespace HireFlow.Services;

/// <summary>
/// Сервіс для парсингу резюме (базова реалізація)
/// В production можна інтегрувати зовнішні сервіси парсингу або AI моделі
/// </summary>
public class ResumeParserService : IResumeParserService
{
    public async Task<ResumeParseResult> ParseResumeAsync(string filePath)
    {
        var result = new ResumeParseResult();

        try
        {
            string text;
            string extension = Path.GetExtension(filePath).ToLowerInvariant();

            if (extension == ".pdf")
            {
                text = await ExtractTextFromPdfAsync(filePath);
            }
            else if (extension == ".docx" || extension == ".doc")
            {
                text = await ExtractTextFromDocxAsync(filePath);
            }
            else if (extension == ".txt")
            {
                text = await File.ReadAllTextAsync(filePath);
            }
            else
            {
                result.Success = false;
                result.ErrorMessage = $"Unsupported file format: {extension}";
                return result;
            }

            return await ParseResumeTextAsync(text);
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = $"Error parsing resume: {ex.Message}";
            return result;
        }
    }

    public Task<ResumeParseResult> ParseResumeTextAsync(string resumeText)
    {
        var result = new ResumeParseResult
        {
            Success = true,
            Confidence = 70 // Default confidence
        };

        if (string.IsNullOrWhiteSpace(resumeText))
        {
            result.Success = false;
            result.ErrorMessage = "Resume text is empty";
            return Task.FromResult(result);
        }

        // Extract email
        result.Email = ExtractEmail(resumeText);
        if (!string.IsNullOrWhiteSpace(result.Email))
            result.Confidence += 5;

        // Extract phone
        result.Phone = ExtractPhone(resumeText);
        if (!string.IsNullOrWhiteSpace(result.Phone))
            result.Confidence += 5;

        // Extract LinkedIn
        result.LinkedInUrl = ExtractLinkedIn(resumeText);
        if (!string.IsNullOrWhiteSpace(result.LinkedInUrl))
            result.Confidence += 5;

        // Extract name (simple heuristic - first line or text before email)
        result.FullName = ExtractName(resumeText);
        if (!string.IsNullOrWhiteSpace(result.FullName))
            result.Confidence += 5;

        // Extract skills
        result.Skills = ExtractSkills(resumeText);
        if (result.Skills.Any())
            result.Confidence += 5;

        // Extract years of experience
        result.YearsOfExperience = ExtractYearsOfExperience(resumeText);

        // Extract current position and company
        ExtractCurrentEmployment(resumeText, result);

        // Extract location
        result.Location = ExtractLocation(resumeText);

        // Store full work history and education for reference
        result.WorkHistory = resumeText; // In real app, would extract structured data
        result.Education = ExtractEducation(resumeText);

        result.Confidence = Math.Min(100, result.Confidence);

        return Task.FromResult(result);
    }

    public Task<string> ExtractTextFromPdfAsync(string filePath)
    {
        // В production варто використати бібліотеку типу iTextSharp, PdfPig або подібні
        // Для demo повертаємо заглушку
        throw new NotImplementedException(
            "PDF parsing requires external library. " +
            "Install NuGet package: itext7 or PdfPig for production use.");
    }

    public Task<string> ExtractTextFromDocxAsync(string filePath)
    {
        // В production варто використати DocumentFormat.OpenXml
        // Для demo повертаємо заглушку
        throw new NotImplementedException(
            "DOCX parsing requires external library. " +
            "Install NuGet package: DocumentFormat.OpenXml for production use.");
    }

    // Helper methods for extraction
    private string? ExtractEmail(string text)
    {
        var emailPattern = @"\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Z|a-z]{2,}\b";
        var match = Regex.Match(text, emailPattern);
        return match.Success ? match.Value : null;
    }

    private string? ExtractPhone(string text)
    {
        // Matches various phone formats
        var phonePatterns = new[]
        {
            @"\+?\d{1,3}[-.\s]?\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{2,4}[-.\s]?\d{2,4}",
            @"\+?\d{10,15}"
        };

        foreach (var pattern in phonePatterns)
        {
            var match = Regex.Match(text, pattern);
            if (match.Success)
                return match.Value.Trim();
        }

        return null;
    }

    private string? ExtractLinkedIn(string text)
    {
        var linkedInPattern = @"(https?://)?(www\.)?linkedin\.com/in/[\w-]+/?";
        var match = Regex.Match(text, linkedInPattern, RegexOptions.IgnoreCase);
        return match.Success ? match.Value : null;
    }

    private string? ExtractName(string text)
    {
        // Simple heuristic: take first line or text before email
        var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length > 0)
        {
            var firstLine = lines[0].Trim();
            // Check if it looks like a name (2-4 words, not too long)
            var words = firstLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length >= 2 && words.Length <= 4 && firstLine.Length < 50)
            {
                return firstLine;
            }
        }

        // Try to find name pattern (capitalized words before email)
        var emailIndex = text.IndexOf('@');
        if (emailIndex > 0)
        {
            var beforeEmail = text.Substring(0, emailIndex);
            var namePattern = @"([A-Z][a-z]+\s+[A-Z][a-z]+(?:\s+[A-Z][a-z]+)?)";
            var match = Regex.Match(beforeEmail, namePattern);
            if (match.Success)
                return match.Value.Trim();
        }

        return null;
    }

    private List<string> ExtractSkills(string text)
    {
        var skills = new List<string>();

        // Common technology skills to look for
        var techSkills = new[]
        {
            "C#", ".NET", "ASP.NET", "ASP.NET Core", ".NET Core", "Entity Framework",
            "Azure", "AWS", "SQL Server", "PostgreSQL", "MongoDB", "Redis",
            "JavaScript", "TypeScript", "React", "Angular", "Vue.js", "Node.js",
            "Python", "Java", "Kotlin", "Swift", "Go", "Rust", "PHP",
            "Docker", "Kubernetes", "CI/CD", "DevOps", "Jenkins", "GitLab",
            "REST API", "GraphQL", "Microservices", "SOLID", "DDD",
            "HTML", "CSS", "SASS", "Bootstrap", "Tailwind",
            "Git", "Agile", "Scrum", "TDD", "Unit Testing",
            "RabbitMQ", "Kafka", "Elasticsearch", "SignalR"
        };

        foreach (var skill in techSkills)
        {
            if (text.Contains(skill, StringComparison.OrdinalIgnoreCase))
            {
                skills.Add(skill);
            }
        }

        return skills.Distinct().ToList();
    }

    private int? ExtractYearsOfExperience(string text)
    {
        // Look for patterns like "5 years of experience", "3+ years"
        var patterns = new[]
        {
            @"(\d+)\+?\s*(?:years?|років|роки)\s+(?:of\s+)?(?:experience|досвіду)",
            @"(?:experience|досвід)[:\s]+(\d+)\+?\s*(?:years?|років|роки)"
        };

        foreach (var pattern in patterns)
        {
            var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
            if (match.Success && int.TryParse(match.Groups[1].Value, out int years))
            {
                return years;
            }
        }

        // Try to count employment periods
        var datePattern = @"\b(19|20)\d{2}\b";
        var dates = Regex.Matches(text, datePattern)
            .Select(m => int.Parse(m.Value))
            .OrderBy(y => y)
            .ToList();

        if (dates.Count >= 2)
        {
            int firstYear = dates.First();
            int lastYear = dates.Last();
            if (lastYear >= DateTime.Now.Year - 1) // Still working
            {
                return DateTime.Now.Year - firstYear;
            }
        }

        return null;
    }

    private void ExtractCurrentEmployment(string text, ResumeParseResult result)
    {
        // Look for patterns like "Current Position at Company"
        // This is a simplified version
        var employmentPattern = @"(?:Current|Present|Поточна)[:\s]+([^\n]+)";
        var match = Regex.Match(text, employmentPattern, RegexOptions.IgnoreCase);
        
        if (match.Success)
        {
            var employment = match.Groups[1].Value.Trim();
            var parts = employment.Split(new[] { " at ", " в ", " - " }, StringSplitOptions.None);
            
            if (parts.Length >= 2)
            {
                result.CurrentPosition = parts[0].Trim();
                result.CurrentCompany = parts[1].Trim();
            }
            else
            {
                result.CurrentPosition = employment;
            }
        }
    }

    private string? ExtractLocation(string text)
    {
        // Look for Ukrainian cities or location patterns
        var cities = new[] 
        { 
            "Kyiv", "Київ", "Kiev", 
            "Lviv", "Львів", 
            "Kharkiv", "Харків", 
            "Odesa", "Одеса",
            "Dnipro", "Дніпро",
            "Zaporizhzhia", "Запоріжжя",
            "Remote", "Віддалено"
        };

        foreach (var city in cities)
        {
            if (text.Contains(city, StringComparison.OrdinalIgnoreCase))
            {
                return city;
            }
        }

        return null;
    }

    private string? ExtractEducation(string text)
    {
        // Look for education section
        var educationPattern = @"(?:Education|Освіта)[:\s]+([^\n]{20,200})";
        var match = Regex.Match(text, educationPattern, RegexOptions.IgnoreCase);
        
        return match.Success ? match.Groups[1].Value.Trim() : null;
    }
}
