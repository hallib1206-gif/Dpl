using HireFlow.Models;

namespace HireFlow.Services;

/// <summary>
/// Сервіс для роботи з кандидатами
/// </summary>
public class CandidateService : ICandidateService
{
    private readonly List<Candidate> _candidates = new();
    private int _nextId = 1;

    public CandidateService()
    {
        // Додаємо тестові дані
        SeedTestData();
    }

    private void SeedTestData()
    {
        var testCandidates = new List<Candidate>
        {
            new Candidate
            {
                Id = _nextId++,
                FirstName = "Олександр",
                LastName = "Петренко",
                Email = "oleksandr.petrenko@example.com",
                Phone = "+380501234567",
                LinkedInUrl = "https://linkedin.com/in/oleksandr-petrenko",
                CurrentPosition = "Senior .NET Developer",
                CurrentCompany = "TechCorp Ukraine",
                YearsOfExperience = 7,
                Skills = "C#, .NET Core, Azure, SQL Server, Angular, Docker, Kubernetes",
                ExpectedSalary = 5000,
                SalaryCurrency = "USD",
                Location = "Київ",
                Source = CandidateSource.LinkedIn,
                Notes = "Відмінний кандидат з сильними навичками у .NET та cloud технологіях",
                Tags = "Senior, .NET, Cloud",
                InTalentPool = true,
                CreatedAt = DateTime.UtcNow.AddDays(-45),
                UpdatedAt = DateTime.UtcNow.AddDays(-45)
            },
            new Candidate
            {
                Id = _nextId++,
                FirstName = "Марія",
                LastName = "Коваленко",
                Email = "maria.kovalenko@example.com",
                Phone = "+380672345678",
                LinkedInUrl = "https://linkedin.com/in/maria-kovalenko",
                CurrentPosition = "Full-Stack Developer",
                CurrentCompany = "Digital Solutions",
                YearsOfExperience = 4,
                Skills = "JavaScript, React, Node.js, MongoDB, AWS, TypeScript, Redux",
                ExpectedSalary = 3500,
                SalaryCurrency = "USD",
                Location = "Львів",
                Source = CandidateSource.Website,
                Notes = "Має досвід роботи з React та Node.js. Зацікавлена в remote роботі.",
                Tags = "Middle, Full-Stack, JavaScript",
                InTalentPool = false,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30)
            },
            new Candidate
            {
                Id = _nextId++,
                FirstName = "Дмитро",
                LastName = "Шевченко",
                Email = "dmytro.shevchenko@example.com",
                Phone = "+380933456789",
                CurrentPosition = "DevOps Engineer",
                CurrentCompany = "CloudTech",
                YearsOfExperience = 5,
                Skills = "Docker, Kubernetes, Jenkins, GitLab CI, Terraform, AWS, Linux, Python",
                ExpectedSalary = 4500,
                SalaryCurrency = "USD",
                Location = "Харків",
                Source = CandidateSource.Referral,
                Notes = "Рекомендація від Олени Іваненко. Сильний DevOps фахівець.",
                Tags = "Senior, DevOps, Cloud",
                InTalentPool = true,
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow.AddDays(-20)
            },
            new Candidate
            {
                Id = _nextId++,
                FirstName = "Анна",
                LastName = "Бондаренко",
                Email = "anna.bondarenko@example.com",
                Phone = "+380504567890",
                LinkedInUrl = "https://linkedin.com/in/anna-bondarenko",
                CurrentPosition = "Junior Frontend Developer",
                CurrentCompany = "StartupHub",
                YearsOfExperience = 1,
                Skills = "HTML, CSS, JavaScript, React, Git, Figma",
                ExpectedSalary = 1500,
                SalaryCurrency = "USD",
                Location = "Київ",
                Source = CandidateSource.JobBoard,
                Notes = "Молодий спеціаліст з великим потенціалом. Активно навчається.",
                Tags = "Junior, Frontend, React",
                InTalentPool = false,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-10)
            },
            new Candidate
            {
                Id = _nextId++,
                FirstName = "Ігор",
                LastName = "Мельник",
                Email = "ihor.melnyk@example.com",
                Phone = "+380635678901",
                LinkedInUrl = "https://linkedin.com/in/ihor-melnyk",
                CurrentPosition = "QA Automation Engineer",
                CurrentCompany = "QualityFirst",
                YearsOfExperience = 3,
                Skills = "Selenium, Java, TestNG, Jenkins, REST API, Postman, SQL",
                ExpectedSalary = 2800,
                SalaryCurrency = "USD",
                Location = "Дніпро",
                Source = CandidateSource.LinkedIn,
                Notes = "Досвід у автоматизації тестування. Знає Java та Selenium.",
                Tags = "Middle, QA, Automation",
                InTalentPool = true,
                CreatedAt = DateTime.UtcNow.AddDays(-15),
                UpdatedAt = DateTime.UtcNow.AddDays(-15)
            },
            new Candidate
            {
                Id = _nextId++,
                FirstName = "Тетяна",
                LastName = "Savchuk",
                Email = "tetiana.savchuk@example.com",
                Phone = "+380976789012",
                CurrentPosition = "Business Analyst",
                CurrentCompany = "FinTech Solutions",
                YearsOfExperience = 6,
                Skills = "BABOK, UML, BPMN, SQL, Jira, Confluence, Agile, Scrum",
                ExpectedSalary = 3000,
                SalaryCurrency = "USD",
                Location = "Одеса",
                Source = CandidateSource.Email,
                Notes = "Досвід роботи з фінансовими проектами. Сильні аналітичні навички.",
                Tags = "Senior, BA, FinTech",
                InTalentPool = false,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new Candidate
            {
                Id = _nextId++,
                FirstName = "Сергій",
                LastName = "Козак",
                Email = "serhiy.kozak@example.com",
                Phone = "+380508901234",
                LinkedInUrl = "https://linkedin.com/in/serhiy-kozak",
                CurrentPosition = "Python Developer",
                CurrentCompany = "DataLab",
                YearsOfExperience = 4,
                Skills = "Python, Django, Flask, PostgreSQL, Redis, Celery, REST API, Docker",
                ExpectedSalary = 4000,
                SalaryCurrency = "USD",
                Location = "Київ",
                Source = CandidateSource.LinkedIn,
                Notes = "Backend розробник з фокусом на Python. Є досвід з ML проектами.",
                Tags = "Middle, Python, Backend",
                InTalentPool = true,
                CreatedAt = DateTime.UtcNow.AddDays(-25),
                UpdatedAt = DateTime.UtcNow.AddDays(-25)
            },
            new Candidate
            {
                Id = _nextId++,
                FirstName = "Наталія",
                LastName = "Білик",
                Email = "nataliia.bilyk@example.com",
                Phone = "+380679012345",
                CurrentPosition = "UI/UX Designer",
                CurrentCompany = "Design Studio",
                YearsOfExperience = 5,
                Skills = "Figma, Sketch, Adobe XD, Photoshop, Illustrator, Prototyping, User Research",
                ExpectedSalary = 2500,
                SalaryCurrency = "USD",
                Location = "Львів",
                Source = CandidateSource.Website,
                Notes = "Креативний дизайнер з портфоліо успішних проектів.",
                Tags = "Senior, Design, UI/UX",
                InTalentPool = false,
                CreatedAt = DateTime.UtcNow.AddDays(-12),
                UpdatedAt = DateTime.UtcNow.AddDays(-12)
            },
            new Candidate
            {
                Id = _nextId++,
                FirstName = "Андрій",
                LastName = "Ткаченко",
                Email = "andriy.tkachenko@example.com",
                Phone = "+380931234567",
                LinkedInUrl = "https://linkedin.com/in/andriy-tkachenko",
                CurrentPosition = "Project Manager",
                CurrentCompany = "AgileWorks",
                YearsOfExperience = 8,
                Skills = "Agile, Scrum, Kanban, Jira, MS Project, Risk Management, Stakeholder Management",
                ExpectedSalary = 4500,
                SalaryCurrency = "USD",
                Location = "Київ",
                Source = CandidateSource.Referral,
                Notes = "Досвідчений PM з сертифікаціями PMP та Scrum Master.",
                Tags = "Senior, PM, Agile",
                InTalentPool = true,
                CreatedAt = DateTime.UtcNow.AddDays(-18),
                UpdatedAt = DateTime.UtcNow.AddDays(-18)
            },
            new Candidate
            {
                Id = _nextId++,
                FirstName = "Віктор",
                LastName = "Романенко",
                Email = "viktor.romanenko@example.com",
                Phone = "+380502345678",
                CurrentPosition = "Data Analyst",
                CurrentCompany = "Analytics Pro",
                YearsOfExperience = 3,
                Skills = "SQL, Python, Power BI, Tableau, Excel, Statistics, Data Visualization",
                ExpectedSalary = 2200,
                SalaryCurrency = "USD",
                Location = "Харків",
                Source = CandidateSource.JobBoard,
                Notes = "Аналітик з фокусом на візуалізації даних та звітності.",
                Tags = "Middle, Analytics, BI",
                InTalentPool = false,
                CreatedAt = DateTime.UtcNow.AddDays(-8),
                UpdatedAt = DateTime.UtcNow.AddDays(-8)
            },
            new Candidate
            {
                Id = _nextId++,
                FirstName = "Олена",
                LastName = "Ковальчук",
                Email = "olena.kovalchuk@example.com",
                Phone = "+380673456789",
                LinkedInUrl = "https://linkedin.com/in/olena-kovalchuk",
                CurrentPosition = "Senior Java Developer",
                CurrentCompany = "Enterprise Solutions",
                YearsOfExperience = 9,
                Skills = "Java, Spring Boot, Microservices, Hibernate, PostgreSQL, Kafka, Redis, Docker",
                ExpectedSalary = 5500,
                SalaryCurrency = "USD",
                Location = "Київ",
                Source = CandidateSource.LinkedIn,
                Notes = "Expert у Java та enterprise архітектурах. Лідерські якості.",
                Tags = "Senior, Java, Microservices",
                InTalentPool = true,
                CreatedAt = DateTime.UtcNow.AddDays(-35),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new Candidate
            {
                Id = _nextId++,
                FirstName = "Максим",
                LastName = "Лисенко",
                Email = "maksym.lysenko@example.com",
                Phone = "+380634567890",
                CurrentPosition = "Mobile Developer",
                CurrentCompany = "MobileFirst",
                YearsOfExperience = 2,
                Skills = "Flutter, Dart, Firebase, REST API, Git, Mobile UI/UX",
                ExpectedSalary = 2000,
                SalaryCurrency = "USD",
                Location = "Львів",
                Source = CandidateSource.Website,
                Notes = "Молодий Flutter розробник з декількома опублікованими додатками.",
                Tags = "Junior, Mobile, Flutter",
                InTalentPool = false,
                CreatedAt = DateTime.UtcNow.AddDays(-7),
                UpdatedAt = DateTime.UtcNow.AddDays(-7)
            }
        };

        _candidates.AddRange(testCandidates);
    }

    public Task<List<Candidate>> GetAllCandidatesAsync()
    {
        return Task.FromResult(_candidates.ToList());
    }

    public Task<Candidate?> GetCandidateByIdAsync(int id)
    {
        var candidate = _candidates.FirstOrDefault(c => c.Id == id);
        return Task.FromResult(candidate);
    }

    public Task<Candidate?> GetCandidateByEmailAsync(string email)
    {
        var candidate = _candidates.FirstOrDefault(c => 
            c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(candidate);
    }

    public Task<Candidate> CreateCandidateAsync(Candidate candidate)
    {
        candidate.Id = _nextId++;
        candidate.CreatedAt = DateTime.UtcNow;
        candidate.UpdatedAt = DateTime.UtcNow;
        _candidates.Add(candidate);
        return Task.FromResult(candidate);
    }

    public Task<Candidate> UpdateCandidateAsync(Candidate candidate)
    {
        var existing = _candidates.FirstOrDefault(c => c.Id == candidate.Id);
        if (existing == null)
        {
            throw new InvalidOperationException($"Candidate with ID {candidate.Id} not found");
        }

        // Update properties
        existing.FirstName = candidate.FirstName;
        existing.LastName = candidate.LastName;
        existing.Email = candidate.Email;
        existing.Phone = candidate.Phone;
        existing.LinkedInUrl = candidate.LinkedInUrl;
        existing.CurrentPosition = candidate.CurrentPosition;
        existing.CurrentCompany = candidate.CurrentCompany;
        existing.YearsOfExperience = candidate.YearsOfExperience;
        existing.Skills = candidate.Skills;
        existing.ExpectedSalary = candidate.ExpectedSalary;
        existing.SalaryCurrency = candidate.SalaryCurrency;
        existing.Location = candidate.Location;
        existing.Notes = candidate.Notes;
        existing.Tags = candidate.Tags;
        existing.InTalentPool = candidate.InTalentPool;
        existing.UpdatedAt = DateTime.UtcNow;

        return Task.FromResult(existing);
    }

    public Task<bool> DeleteCandidateAsync(int id)
    {
        var candidate = _candidates.FirstOrDefault(c => c.Id == id);
        if (candidate == null)
        {
            return Task.FromResult(false);
        }

        _candidates.Remove(candidate);
        return Task.FromResult(true);
    }

    public Task<DuplicateCheckResult> CheckDuplicatesAsync(string email, string? fullName = null, string? phone = null, string? linkedInUrl = null)
    {
        var result = new DuplicateCheckResult();

        // Exact match по email (100% дублікат)
        var emailMatch = _candidates.FirstOrDefault(c => 
            c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        
        if (emailMatch != null)
        {
            result.PossibleDuplicates.Add(new CandidateDuplicateInfo
            {
                Candidate = emailMatch,
                SimilarityScore = 100,
                MatchReason = "Exact email match",
                IsExactMatch = true
            });
            return Task.FromResult(result);
        }

        // LinkedIn URL match
        if (!string.IsNullOrWhiteSpace(linkedInUrl))
        {
            var linkedInMatch = _candidates.FirstOrDefault(c => 
                !string.IsNullOrWhiteSpace(c.LinkedInUrl) && 
                c.LinkedInUrl.Equals(linkedInUrl, StringComparison.OrdinalIgnoreCase));
            
            if (linkedInMatch != null)
            {
                result.PossibleDuplicates.Add(new CandidateDuplicateInfo
                {
                    Candidate = linkedInMatch,
                    SimilarityScore = 95,
                    MatchReason = "LinkedIn URL match",
                    IsExactMatch = true
                });
            }
        }

        // Fuzzy match по ПІБ + телефон
        if (!string.IsNullOrWhiteSpace(fullName) && !string.IsNullOrWhiteSpace(phone))
        {
            var phoneNormalized = NormalizePhone(phone);
            
            foreach (var candidate in _candidates)
            {
                var candidatePhoneNormalized = NormalizePhone(candidate.Phone ?? "");
                
                if (candidatePhoneNormalized == phoneNormalized && !string.IsNullOrWhiteSpace(phoneNormalized))
                {
                    var nameSimilarity = CalculateStringSimilarity(fullName, candidate.FullName);
                    
                    if (nameSimilarity > 85)
                    {
                        result.PossibleDuplicates.Add(new CandidateDuplicateInfo
                        {
                            Candidate = candidate,
                            SimilarityScore = nameSimilarity,
                            MatchReason = $"Name similarity ({nameSimilarity}%) + phone match",
                            IsExactMatch = false
                        });
                    }
                }
            }
        }

        return Task.FromResult(result);
    }

    public Task<Candidate> MergeCandidatesAsync(int primaryCandidateId, int duplicateCandidateId)
    {
        var primary = _candidates.FirstOrDefault(c => c.Id == primaryCandidateId);
        var duplicate = _candidates.FirstOrDefault(c => c.Id == duplicateCandidateId);

        if (primary == null || duplicate == null)
        {
            throw new InvalidOperationException("One or both candidates not found");
        }

        // Merge logic: keep primary, but fill in missing fields from duplicate
        if (string.IsNullOrWhiteSpace(primary.Phone) && !string.IsNullOrWhiteSpace(duplicate.Phone))
            primary.Phone = duplicate.Phone;
        
        if (string.IsNullOrWhiteSpace(primary.LinkedInUrl) && !string.IsNullOrWhiteSpace(duplicate.LinkedInUrl))
            primary.LinkedInUrl = duplicate.LinkedInUrl;
        
        if (primary.YearsOfExperience < duplicate.YearsOfExperience)
            primary.YearsOfExperience = duplicate.YearsOfExperience;

        // Merge skills
        var primarySkills = primary.Skills.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToHashSet();
        var duplicateSkills = duplicate.Skills.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim());
        
        foreach (var skill in duplicateSkills)
        {
            primarySkills.Add(skill);
        }
        
        primary.Skills = string.Join(", ", primarySkills);

        // Merge notes
        if (!string.IsNullOrWhiteSpace(duplicate.Notes))
        {
            primary.Notes = string.IsNullOrWhiteSpace(primary.Notes) 
                ? duplicate.Notes 
                : $"{primary.Notes}\n\n[Merged from duplicate profile]: {duplicate.Notes}";
        }

        // Transfer applications from duplicate to primary
        // This would be handled by JobApplicationService in a real implementation

        primary.UpdatedAt = DateTime.UtcNow;

        // Remove duplicate
        _candidates.Remove(duplicate);

        return Task.FromResult(primary);
    }

    public Task<List<Candidate>> SearchCandidatesAsync(string? searchTerm = null, List<string>? skills = null, int? minExperience = null, bool? inTalentPool = null)
    {
        var query = _candidates.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(c => 
                c.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                c.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                c.Skills.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                (c.CurrentPosition != null && c.CurrentPosition.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)));
        }

        if (skills != null && skills.Any())
        {
            query = query.Where(c => 
                skills.Any(skill => c.Skills.Contains(skill, StringComparison.OrdinalIgnoreCase)));
        }

        if (minExperience.HasValue)
        {
            query = query.Where(c => c.YearsOfExperience >= minExperience.Value);
        }

        if (inTalentPool.HasValue)
        {
            query = query.Where(c => c.InTalentPool == inTalentPool.Value);
        }

        return Task.FromResult(query.ToList());
    }

    public Task<bool> AddToTalentPoolAsync(int candidateId)
    {
        var candidate = _candidates.FirstOrDefault(c => c.Id == candidateId);
        if (candidate == null)
        {
            return Task.FromResult(false);
        }

        candidate.InTalentPool = true;
        candidate.UpdatedAt = DateTime.UtcNow;
        return Task.FromResult(true);
    }

    public Task<List<Candidate>> GetTalentPoolCandidatesAsync()
    {
        return Task.FromResult(_candidates.Where(c => c.InTalentPool).ToList());
    }

    // Helper methods
    private string NormalizePhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return string.Empty;
        
        // Remove all non-digit characters
        return new string(phone.Where(char.IsDigit).ToArray());
    }

    private int CalculateStringSimilarity(string s1, string s2)
    {
        if (string.IsNullOrWhiteSpace(s1) || string.IsNullOrWhiteSpace(s2))
            return 0;

        s1 = s1.ToLowerInvariant();
        s2 = s2.ToLowerInvariant();

        if (s1 == s2)
            return 100;

        // Simple Levenshtein distance based similarity
        int distance = LevenshteinDistance(s1, s2);
        int maxLength = Math.Max(s1.Length, s2.Length);
        
        if (maxLength == 0)
            return 100;

        return (int)((1.0 - (double)distance / maxLength) * 100);
    }

    private int LevenshteinDistance(string s1, string s2)
    {
        int[,] d = new int[s1.Length + 1, s2.Length + 1];

        for (int i = 0; i <= s1.Length; i++)
            d[i, 0] = i;

        for (int j = 0; j <= s2.Length; j++)
            d[0, j] = j;

        for (int j = 1; j <= s2.Length; j++)
        {
            for (int i = 1; i <= s1.Length; i++)
            {
                int cost = (s1[i - 1] == s2[j - 1]) ? 0 : 1;
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
            }
        }

        return d[s1.Length, s2.Length];
    }
}
