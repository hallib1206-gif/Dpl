using HireFlow.Models;

namespace HireFlow.Services;

/// <summary>
/// Сервіс для наповнення системи тестовими даними
/// </summary>
public class DataSeeder
{
    private readonly IUserService _userService;
    private readonly IJobService _jobService;
    private readonly ICandidateService _candidateService;
    private readonly IJobApplicationService _applicationService;

    public DataSeeder(
        IUserService userService,
        IJobService jobService,
        ICandidateService candidateService,
        IJobApplicationService applicationService)
    {
        _userService = userService;
        _jobService = jobService;
        _candidateService = candidateService;
        _applicationService = applicationService;
    }

    public async Task SeedAllDataAsync()
    {
        // Перевірка чи дані вже є
        var existingCandidates = await _candidateService.GetAllCandidatesAsync();
        if (existingCandidates.Count > 0)
        {
            return; // Дані вже заповнені
        }

        // Seed Jobs
        await SeedJobsAsync();

        // Seed Candidates
        await SeedCandidatesAsync();

        // Seed Applications
        await SeedApplicationsAsync();
    }

    private async Task SeedJobsAsync()
    {
        var jobs = new List<Job>
        {
            // Open Jobs
            new Job
            {
                Title = "Senior .NET Developer",
                Department = "Engineering",
                Location = "Київ / Remote",
                EmploymentType = "Full-time",
                Description = "Шукаємо досвідченого .NET розробника для роботи над enterprise проектами. Розробка backend сервісів з ASP.NET Core, Azure, microservices.",
                Requirements = "5+ років досвіду з .NET, знання C#, ASP.NET Core, SQL Server, Azure, досвід з microservices архітектурою",
                TechnicalStack = "C#, .NET 8, ASP.NET Core, Azure, SQL Server, Docker, Kubernetes",
                SalaryMin = 80000,
                SalaryMax = 120000,
                SalaryCurrency = "USD",
                Priority = JobPriority.High,
                Status = JobStatus.Open,
                RecruiterId = 1,
                HiringManagerId = 2,
                ApplicantCount = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-2),
                PublishedAt = DateTime.UtcNow.AddDays(-25)
            },
            new Job
            {
                Title = "Frontend Developer (React)",
                Department = "Engineering",
                Location = "Львів / Hybrid",
                EmploymentType = "Full-time",
                Description = "Потрібен талановитий frontend розробник для створення сучасних web додатків. Робота з React та modern frontend stack.",
                Requirements = "3+ років з React, TypeScript, Redux, досвід з REST API інтеграцією",
                TechnicalStack = "React, TypeScript, Redux, HTML5, CSS3, Webpack, Jest",
                SalaryMin = 60000,
                SalaryMax = 90000,
                SalaryCurrency = "USD",
                Priority = JobPriority.Medium,
                Status = JobStatus.Open,
                RecruiterId = 1,
                HiringManagerId = 2,
                ApplicantCount = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                PublishedAt = DateTime.UtcNow.AddDays(-18)
            },
            new Job
            {
                Title = "DevOps Engineer",
                Department = "Infrastructure",
                Location = "Remote",
                EmploymentType = "Full-time",
                Description = "Шукаємо DevOps інженера для автоматизації CI/CD процесів та управління cloud інфраструктурою.",
                Requirements = "4+ років досвіду, знання Azure/AWS, Docker, Kubernetes, Terraform, досвід з CI/CD pipelines",
                TechnicalStack = "Azure, Kubernetes, Docker, Terraform, Jenkins, Prometheus, Grafana",
                SalaryMin = 70000,
                SalaryMax = 110000,
                SalaryCurrency = "USD",
                Priority = JobPriority.Critical,
                Status = JobStatus.Open,
                RecruiterId = 1,
                HiringManagerId = 2,
                ApplicantCount = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-15),
                UpdatedAt = DateTime.UtcNow,
                PublishedAt = DateTime.UtcNow.AddDays(-12)
            },

            // Pending Approval
            new Job
            {
                Title = "QA Automation Engineer",
                Department = "Quality Assurance",
                Location = "Київ",
                EmploymentType = "Full-time",
                Description = "Потрібен QA інженер для автоматизації тестування web та mobile додатків.",
                Requirements = "3+ років досвіду з автоматизацією, знання Selenium, Cypress, Java або Python",
                TechnicalStack = "Selenium, Cypress, Java, Python, TestNG, JUnit",
                SalaryMin = 50000,
                SalaryMax = 75000,
                SalaryCurrency = "USD",
                Priority = JobPriority.Medium,
                Status = JobStatus.PendingApproval,
                RecruiterId = 1,
                HiringManagerId = 2,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-5)
            },

            // Draft
            new Job
            {
                Title = "Product Manager",
                Department = "Product",
                Location = "Київ / Remote",
                EmploymentType = "Full-time",
                Description = "Шукаємо Product Manager для управління розробкою нових продуктів.",
                Requirements = "5+ років досвіду в product management, знання Agile/Scrum методології",
                TechnicalStack = "Jira, Confluence, Figma, SQL, Google Analytics",
                SalaryMin = 70000,
                SalaryMax = 100000,
                SalaryCurrency = "USD",
                Priority = JobPriority.High,
                Status = JobStatus.Draft,
                RecruiterId = 1,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new Job
            {
                Title = "Mobile Developer (Flutter)",
                Department = "Engineering",
                Location = "Remote",
                EmploymentType = "Full-time",
                Description = "Шукаємо Flutter розробника для створення cross-platform mobile додатків.",
                Requirements = "2+ років досвіду з Flutter/Dart, знання iOS/Android платформ",
                TechnicalStack = "Flutter, Dart, Firebase, REST API",
                SalaryMin = 55000,
                SalaryMax = 85000,
                SalaryCurrency = "USD",
                Priority = JobPriority.Low,
                Status = JobStatus.Draft,
                RecruiterId = 1,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            },

            // Needs Revision
            new Job
            {
                Title = "Data Scientist",
                Department = "Analytics",
                Location = "Київ",
                EmploymentType = "Full-time",
                Description = "Потрібен Data Scientist для аналізу даних та побудови ML моделей.",
                Requirements = "3+ років досвіду, знання Python, ML frameworks (TensorFlow/PyTorch), SQL",
                TechnicalStack = "Python, TensorFlow, PyTorch, Pandas, NumPy, SQL",
                SalaryMin = 65000,
                SalaryMax = 95000,
                SalaryCurrency = "USD",
                Priority = JobPriority.Medium,
                Status = JobStatus.NeedsRevision,
                RecruiterId = 1,
                HiringManagerId = 2,
                ApprovalComment = "Потрібно додати більше деталей про конкретні ML проекти та використовувані алгоритми",
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-3)
            },

            // On Hold
            new Job
            {
                Title = "UX/UI Designer",
                Department = "Design",
                Location = "Львів",
                EmploymentType = "Full-time",
                Description = "Шукаємо талановитого UX/UI дизайнера для створення user-friendly інтерфейсів.",
                Requirements = "3+ років досвіду, портфоліо, знання Figma, Adobe XD, досвід UX research",
                TechnicalStack = "Figma, Adobe XD, Sketch, Photoshop, Illustrator",
                SalaryMin = 50000,
                SalaryMax = 80000,
                SalaryCurrency = "USD",
                Priority = JobPriority.Low,
                Status = JobStatus.OnHold,
                RecruiterId = 1,
                HiringManagerId = 2,
                ApplicantCount = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-45),
                UpdatedAt = DateTime.UtcNow.AddDays(-20),
                PublishedAt = DateTime.UtcNow.AddDays(-40)
            }
        };

        foreach (var job in jobs)
        {
            await _jobService.CreateJobAsync(job, job.RecruiterId);
        }
    }

    private async Task SeedCandidatesAsync()
    {
        var candidates = new List<Candidate>
        {
            // Senior .NET Developers
            new Candidate
            {
                FirstName = "Олександр",
                LastName = "Коваленко",
                Email = "o.kovalenko@example.com",
                Phone = "+380501234567",
                LinkedInUrl = "https://linkedin.com/in/o-kovalenko",
                Location = "Київ",
                Skills = "C#, .NET 8, ASP.NET Core, Azure, SQL Server, Docker, Kubernetes, Microservices, REST API, Entity Framework",
                YearsOfExperience = 7,
                CurrentPosition = "Senior Software Engineer",
                CurrentCompany = "TechCorp Ukraine",
                ExpectedSalary = 100000,
                SalaryCurrency = "USD",
                Source = CandidateSource.LinkedIn,
                InTalentPool = true,
                Tags = "Senior, .NET, Azure, Hot Candidate",
                Notes = "Відмінний кандидат з solid background в enterprise розробці. Активно шукає нові можливості.",
                CreatedAt = DateTime.UtcNow.AddDays(-25)
            },
            new Candidate
            {
                FirstName = "Марія",
                LastName = "Петренко",
                Email = "m.petrenko@example.com",
                Phone = "+380672345678",
                LinkedInUrl = "https://linkedin.com/in/m-petrenko",
                Location = "Київ",
                Skills = "C#, .NET, ASP.NET Core, Entity Framework, SQL Server, Angular, Azure DevOps, CI/CD",
                YearsOfExperience = 6,
                CurrentPosition = "Lead Developer",
                CurrentCompany = "SoftServe",
                ExpectedSalary = 95000,
                SalaryCurrency = "USD",
                Source = CandidateSource.Website,
                InTalentPool = true,
                Tags = "Senior, .NET, Full-stack, Leadership",
                Notes = "Сильні leadership навички, досвід з командами 5+ людей. Відмінні soft skills.",
                CreatedAt = DateTime.UtcNow.AddDays(-20)
            },

            // Frontend Developers
            new Candidate
            {
                FirstName = "Дмитро",
                LastName = "Іваненко",
                Email = "d.ivanenko@example.com",
                Phone = "+380933456789",
                Location = "Львів",
                Skills = "React, TypeScript, Redux, JavaScript, HTML5, CSS3, Webpack, Jest, Cypress",
                YearsOfExperience = 4,
                CurrentPosition = "Frontend Developer",
                CurrentCompany = "EPAM Systems",
                ExpectedSalary = 75000,
                SalaryCurrency = "USD",
                Source = CandidateSource.JobBoard,
                InTalentPool = false,
                Tags = "Frontend, React, Mid-level",
                Notes = "Міцний Middle-рівень, готовий до нових викликів",
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            },
            new Candidate
            {
                FirstName = "Анна",
                LastName = "Сидоренко",
                Email = "a.sydorenko@example.com",
                Phone = "+380954567890",
                LinkedInUrl = "https://linkedin.com/in/a-sydorenko",
                Location = "Київ",
                Skills = "React, TypeScript, Next.js, Redux Toolkit, Tailwind CSS, GraphQL, Jest",
                YearsOfExperience = 5,
                CurrentPosition = "Senior Frontend Developer",
                ExpectedSalary = 85000,
                SalaryCurrency = "USD",
                Source = CandidateSource.LinkedIn,
                InTalentPool = true,
                Tags = "Senior, React, Modern stack",
                Notes = "Чудове портфоліо, досвід з e-commerce проектами. Швидко навчається новим технологіям.",
                CreatedAt = DateTime.UtcNow.AddDays(-18)
            },

            // DevOps Engineers
            new Candidate
            {
                FirstName = "Віктор",
                LastName = "Бондаренко",
                Email = "v.bondarenko@example.com",
                Phone = "+380665678901",
                LinkedInUrl = "https://linkedin.com/in/v-bondarenko",
                Location = "Remote",
                Skills = "Azure, AWS, Kubernetes, Docker, Terraform, Jenkins, GitLab CI, Prometheus, Grafana, Ansible",
                YearsOfExperience = 6,
                CurrentPosition = "DevOps Engineer",
                CurrentCompany = "Luxoft",
                ExpectedSalary = 90000,
                SalaryCurrency = "USD",
                Source = CandidateSource.Referral,
                InTalentPool = true,
                Tags = "DevOps, Kubernetes, Senior, Hot",
                Notes = "Рекомендація від Андрія П. Має досвід з великими migration проектами. Шукає remote роботу.",
                CreatedAt = DateTime.UtcNow.AddDays(-12)
            },
            new Candidate
            {
                FirstName = "Сергій",
                LastName = "Мельник",
                Email = "s.melnyk@example.com",
                Phone = "+380977890123",
                Location = "Дніпро",
                Skills = "AWS, Docker, Kubernetes, Ansible, Python, Bash, Jenkins, Terraform",
                YearsOfExperience = 4,
                CurrentPosition = "DevOps Engineer",
                CurrentCompany = "Freelance",
                ExpectedSalary = 70000,
                SalaryCurrency = "USD",
                Source = CandidateSource.JobBoard,
                InTalentPool = false,
                Tags = "DevOps, AWS, Mid-level",
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            },

            // QA Engineers
            new Candidate
            {
                FirstName = "Олена",
                LastName = "Ткаченко",
                Email = "o.tkachenko@example.com",
                Phone = "+380638901234",
                Location = "Київ",
                Skills = "Selenium, Cypress, Java, TestNG, JUnit, API Testing, Postman, REST Assured",
                YearsOfExperience = 5,
                CurrentPosition = "QA Automation Engineer",
                CurrentCompany = "GlobalLogic",
                ExpectedSalary = 60000,
                SalaryCurrency = "USD",
                Source = CandidateSource.LinkedIn,
                InTalentPool = false,
                Tags = "QA, Automation, Senior",
                Notes = "Досвід з різними test frameworks",
                CreatedAt = DateTime.UtcNow.AddDays(-8)
            },

            // Junior/Mid candidates
            new Candidate
            {
                FirstName = "Андрій",
                LastName = "Лисенко",
                Email = "a.lysenko@example.com",
                Phone = "+380509012345",
                Location = "Харків",
                Skills = "C#, .NET, ASP.NET Core, SQL Server, Git, Entity Framework",
                YearsOfExperience = 2,
                CurrentPosition = "Junior .NET Developer",
                CurrentCompany = "Local IT Company",
                ExpectedSalary = 40000,
                SalaryCurrency = "USD",
                Source = CandidateSource.Website,
                InTalentPool = false,
                Tags = "Junior, .NET, Promising",
                Notes = "Молодий та перспективний, швидко вчиться. Потребує менторства.",
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new Candidate
            {
                FirstName = "Ірина",
                LastName = "Гриценко",
                Email = "i.hrytsenko@example.com",
                Phone = "+380670123456",
                Location = "Львів",
                Skills = "JavaScript, React, HTML, CSS, Git, Bootstrap",
                YearsOfExperience = 1,
                CurrentPosition = "Junior Frontend Developer",
                ExpectedSalary = 30000,
                SalaryCurrency = "USD",
                Source = CandidateSource.Manual,
                InTalentPool = false,
                Tags = "Junior, Frontend, Entry-level",
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            },

            // Mobile Developer
            new Candidate
            {
                FirstName = "Павло",
                LastName = "Савченко",
                Email = "p.savchenko@example.com",
                Phone = "+380931234567",
                LinkedInUrl = "https://linkedin.com/in/p-savchenko",
                Location = "Remote",
                Skills = "Flutter, Dart, Firebase, REST API, iOS, Android, Provider, GetX",
                YearsOfExperience = 3,
                CurrentPosition = "Mobile Developer",
                CurrentCompany = "StartUp Inc",
                ExpectedSalary = 65000,
                SalaryCurrency = "USD",
                Source = CandidateSource.LinkedIn,
                InTalentPool = true,
                Tags = "Mobile, Flutter, Mid-level",
                Notes = "Має досвід з публікацією apps в stores",
                CreatedAt = DateTime.UtcNow.AddDays(-7)
            },

            // Data Scientist
            new Candidate
            {
                FirstName = "Юлія",
                LastName = "Кравченко",
                Email = "y.kravchenko@example.com",
                Phone = "+380682345678",
                LinkedInUrl = "https://linkedin.com/in/y-kravchenko",
                Location = "Київ",
                Skills = "Python, TensorFlow, PyTorch, Pandas, NumPy, SQL, Machine Learning, Data Visualization",
                YearsOfExperience = 4,
                CurrentPosition = "Data Scientist",
                CurrentCompany = "DataCorp",
                ExpectedSalary = 80000,
                SalaryCurrency = "USD",
                Source = CandidateSource.Referral,
                InTalentPool = true,
                Tags = "Data Science, ML, Mid-level, PhD",
                Notes = "PhD в Machine Learning, публікації на conferences. Сильний аналітичний background.",
                CreatedAt = DateTime.UtcNow.AddDays(-14)
            },

            // Designer
            new Candidate
            {
                FirstName = "Катерина",
                LastName = "Морозова",
                Email = "k.morozova@example.com",
                Phone = "+380953456789",
                LinkedInUrl = "https://linkedin.com/in/k-morozova",
                Location = "Львів",
                Skills = "Figma, Adobe XD, Sketch, Photoshop, Illustrator, UX Research, Prototyping, Wireframing",
                YearsOfExperience = 4,
                CurrentPosition = "UX/UI Designer",
                CurrentCompany = "Design Studio",
                ExpectedSalary = 65000,
                SalaryCurrency = "USD",
                Source = CandidateSource.Website,
                InTalentPool = false,
                Tags = "Designer, UX/UI, Mid-level",
                Notes = "Чудове портфоліо, досвід з Figma plugins. Працює з enterprise клієнтами.",
                CreatedAt = DateTime.UtcNow.AddDays(-6)
            }
        };

        foreach (var candidate in candidates)
        {
            await _candidateService.CreateCandidateAsync(candidate);
        }
    }

    private async Task SeedApplicationsAsync()
    {
        // Почекаємо трохи щоб дані були створені
        await Task.Delay(500);

        // Отримаємо створені записи
        var jobs = await _jobService.GetAllJobsAsync();
        var candidates = await _candidateService.GetAllCandidatesAsync();

        if (!jobs.Any() || !candidates.Any())
            return;

        // Applications for "Senior .NET Developer" (перша вакансія)
        var seniorNetJob = jobs.FirstOrDefault(j => j.Title.Contains("Senior .NET"));
        var oleksandr = candidates.FirstOrDefault(c => c.FirstName == "Олександр");
        var maria = candidates.FirstOrDefault(c => c.FirstName == "Марія");
        var andriy = candidates.FirstOrDefault(c => c.FirstName == "Андрій");

        if (seniorNetJob != null && oleksandr != null)
        {
            var app1 = new JobApplication
            {
                CandidateId = oleksandr.Id,
                JobId = seniorNetJob.Id,
                Status = ApplicationStatus.Interview,
                MatchScore = 92,
                MatchDetails = "Чудова відповідність: досвід 7 років, всі ключові навички присутні",
                RecruiterNotes = "Провели технічне інтерв'ю - дуже сильний кандидат. Планується зустріч з HM.",
                RecruiterRating = 5,
                AppliedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow.AddDays(-5)
            };
            await _applicationService.CreateApplicationAsync(app1);
        }

        if (seniorNetJob != null && maria != null)
        {
            var app2 = new JobApplication
            {
                CandidateId = maria.Id,
                JobId = seniorNetJob.Id,
                Status = ApplicationStatus.Offered,
                MatchScore = 88,
                MatchDetails = "Висока відповідність: 6 років досвіду, strong technical skills + leadership",
                RecruiterNotes = "Відправили offer, чекаємо на рішення до кінця тижня",
                RecruiterRating = 5,
                AppliedAt = DateTime.UtcNow.AddDays(-18),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            };
            await _applicationService.CreateApplicationAsync(app2);
        }

        if (seniorNetJob != null && andriy != null)
        {
            var app3 = new JobApplication
            {
                CandidateId = andriy.Id,
                JobId = seniorNetJob.Id,
                Status = ApplicationStatus.Rejected,
                MatchScore = 45,
                MatchDetails = "Недостатньо досвіду: тільки 2 роки, бракує senior навичок",
                RecruiterNotes = "Відмовили через недостатній рівень. Запропонували розглянути junior позиції.",
                RecruiterRating = 2,
                AppliedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-3)
            };
            await _applicationService.CreateApplicationAsync(app3);
        }

        // Applications for "Frontend Developer (React)"
        var reactJob = jobs.FirstOrDefault(j => j.Title.Contains("React"));
        var dmytro = candidates.FirstOrDefault(c => c.FirstName == "Дмитро");
        var anna = candidates.FirstOrDefault(c => c.FirstName == "Анна");
        var iryna = candidates.FirstOrDefault(c => c.FirstName == "Ірина");

        if (reactJob != null && dmytro != null)
        {
            var app4 = new JobApplication
            {
                CandidateId = dmytro.Id,
                JobId = reactJob.Id,
                Status = ApplicationStatus.Screening,
                MatchScore = 78,
                MatchDetails = "Гарна відповідність: 4 роки з React, всі основні навички є",
                RecruiterNotes = "Плануємо телефонне інтерв'ю на наступний тиждень",
                RecruiterRating = 4,
                AppliedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-8)
            };
            await _applicationService.CreateApplicationAsync(app4);
        }

        if (reactJob != null && anna != null)
        {
            var app5 = new JobApplication
            {
                CandidateId = anna.Id,
                JobId = reactJob.Id,
                Status = ApplicationStatus.TechnicalTest,
                MatchScore = 85,
                MatchDetails = "Відмінна відповідність: 5 років, Next.js experience, modern stack",
                RecruiterNotes = "Пройшла скринінг, відправили test task. Deadline - 3 дні.",
                RecruiterRating = 5,
                AppliedAt = DateTime.UtcNow.AddDays(-15),
                UpdatedAt = DateTime.UtcNow.AddDays(-7)
            };
            await _applicationService.CreateApplicationAsync(app5);
        }

        if (reactJob != null && iryna != null)
        {
            var app6 = new JobApplication
            {
                CandidateId = iryna.Id,
                JobId = reactJob.Id,
                Status = ApplicationStatus.New,
                MatchScore = 55,
                MatchDetails = "Початковий рівень: тільки 1 рік досвіду. Потребує перевірки.",
                AppliedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            };
            await _applicationService.CreateApplicationAsync(app6);
        }

        // Applications for "DevOps Engineer"
        var devopsJob = jobs.FirstOrDefault(j => j.Title.Contains("DevOps"));
        var viktor = candidates.FirstOrDefault(c => c.FirstName == "Віктор");
        var serhiy = candidates.FirstOrDefault(c => c.FirstName == "Сергій");

        if (devopsJob != null && viktor != null)
        {
            var app7 = new JobApplication
            {
                CandidateId = viktor.Id,
                JobId = devopsJob.Id,
                Status = ApplicationStatus.PendingDecision,
                MatchScore = 90,
                MatchDetails = "Чудова відповідність: 6 років, Azure + AWS + K8s experience",
                RecruiterNotes = "Пройшов всі етапи успішно, чекаємо фінального рішення від HM",
                RecruiterRating = 5,
                AppliedAt = DateTime.UtcNow.AddDays(-12),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            };
            await _applicationService.CreateApplicationAsync(app7);
        }

        if (devopsJob != null && serhiy != null)
        {
            var app8 = new JobApplication
            {
                CandidateId = serhiy.Id,
                JobId = devopsJob.Id,
                Status = ApplicationStatus.Interview,
                MatchScore = 72,
                MatchDetails = "Гарна відповідність: досвід з AWS та K8s, але бракує Azure",
                RecruiterNotes = "Призначено technical interview на наступний тиждень",
                RecruiterRating = 4,
                AppliedAt = DateTime.UtcNow.AddDays(-8),
                UpdatedAt = DateTime.UtcNow.AddDays(-4)
            };
            await _applicationService.CreateApplicationAsync(app8);
        }

        // Applications for "QA Automation Engineer" (в статусі PendingApproval, тому не очікуємо заявок)
        var qaJob = jobs.FirstOrDefault(j => j.Title.Contains("QA"));
        var olena = candidates.FirstOrDefault(c => c.FirstName == "Олена");

        if (qaJob != null && olena != null)
        {
            var app9 = new JobApplication
            {
                CandidateId = olena.Id,
                JobId = qaJob.Id,
                Status = ApplicationStatus.Reviewed,
                MatchScore = 82,
                MatchDetails = "Висока відповідність: 5 років, Selenium + Cypress + Java",
                RecruiterNotes = "Резюме виглядає перспективно, плануємо зв'язатись після затвердження вакансії",
                RecruiterRating = 4,
                AppliedAt = DateTime.UtcNow.AddDays(-6),
                UpdatedAt = DateTime.UtcNow.AddDays(-5)
            };
            await _applicationService.CreateApplicationAsync(app9);
        }
    }
}
