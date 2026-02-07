using HireFlow.Models;

namespace HireFlow.Services;

/// <summary>
/// Реалізація сервісу для роботи з вакансіями (In-Memory для демонстрації)
/// </summary>
public class JobService : IJobService
{
    private readonly List<Job> _jobs = new();
    private readonly List<User> _users = new();
    private readonly List<JobAuditLog> _auditLogs = new();
    private int _nextJobId = 1;
    private int _nextAuditLogId = 1;

    public JobService()
    {
        // Ініціалізація тестових даних
        InitializeSampleData();
    }

    #region Загальні операції

    public Task<Job?> GetJobByIdAsync(int jobId)
    {
        var job = _jobs.FirstOrDefault(j => j.Id == jobId);
        if (job != null)
        {
            job.Recruiter = _users.FirstOrDefault(u => u.Id == job.RecruiterId);
            job.HiringManager = _users.FirstOrDefault(u => u.Id == job.HiringManagerId);
            job.AuditLogs = _auditLogs.Where(a => a.JobId == jobId).ToList();
        }
        return Task.FromResult(job);
    }

    public Task<List<Job>> GetAllJobsAsync()
    {
        foreach (var job in _jobs)
        {
            job.Recruiter = _users.FirstOrDefault(u => u.Id == job.RecruiterId);
            job.HiringManager = _users.FirstOrDefault(u => u.Id == job.HiringManagerId);
        }
        return Task.FromResult(_jobs.OrderByDescending(j => j.CreatedAt).ToList());
    }

    #endregion

    #region Операції рекрутера

    public Task<Job> CreateJobAsync(Job job, int recruiterId)
    {
        job.Id = _nextJobId++;
        job.RecruiterId = recruiterId;
        job.Status = JobStatus.Draft;
        job.CreatedAt = DateTime.UtcNow;
        job.UpdatedAt = DateTime.UtcNow;
        
        _jobs.Add(job);
        
        AddAuditLog(job.Id, recruiterId, "Created", "Вакансію створено", null, job.Title);
        
        return Task.FromResult(job);
    }

    public Task<Job> UpdateJobAsync(Job job, int userId)
    {
        var existingJob = _jobs.FirstOrDefault(j => j.Id == job.Id);
        if (existingJob == null)
            throw new InvalidOperationException("Вакансію не знайдено");

        // Можна оновлювати тільки Draft або NeedsRevision
        if (existingJob.Status != JobStatus.Draft && existingJob.Status != JobStatus.NeedsRevision)
            throw new InvalidOperationException("Неможливо оновити вакансію в поточному статусі");

        existingJob.Title = job.Title;
        existingJob.Description = job.Description;
        existingJob.Requirements = job.Requirements;
        existingJob.TechnicalStack = job.TechnicalStack;
        existingJob.SalaryMin = job.SalaryMin;
        existingJob.SalaryMax = job.SalaryMax;
        existingJob.SalaryCurrency = job.SalaryCurrency;
        existingJob.Department = job.Department;
        existingJob.Location = job.Location;
        existingJob.EmploymentType = job.EmploymentType;
        existingJob.Priority = job.Priority;
        existingJob.HiringManagerId = job.HiringManagerId;
        existingJob.UpdatedAt = DateTime.UtcNow;

        AddAuditLog(existingJob.Id, userId, "Updated", "Вакансію оновлено", null, null);

        return Task.FromResult(existingJob);
    }

    public Task<Job> SubmitForApprovalAsync(int jobId, int recruiterId)
    {
        var job = _jobs.FirstOrDefault(j => j.Id == jobId);
        if (job == null)
            throw new InvalidOperationException("Вакансію не знайдено");

        if (job.Status != JobStatus.Draft && job.Status != JobStatus.NeedsRevision)
            throw new InvalidOperationException("Неможливо відправити на погодження вакансію в поточному статусі");

        job.Status = JobStatus.PendingApproval;
        job.UpdatedAt = DateTime.UtcNow;

        AddAuditLog(jobId, recruiterId, "SubmittedForApproval", 
            "Вакансію відправлено на погодження Hiring Manager", 
            job.Status.ToString(), JobStatus.PendingApproval.ToString());

        return Task.FromResult(job);
    }

    public Task<Job> PublishJobAsync(int jobId, int recruiterId)
    {
        var job = _jobs.FirstOrDefault(j => j.Id == jobId);
        if (job == null)
            throw new InvalidOperationException("Вакансію не знайдено");

        if (job.Status != JobStatus.Open)
            throw new InvalidOperationException("Опублікувати можна тільки погоджені вакансії");

        job.PublishedAt = DateTime.UtcNow;
        job.UpdatedAt = DateTime.UtcNow;

        AddAuditLog(jobId, recruiterId, "Published", 
            "Вакансію опубліковано на job boards", null, null);

        return Task.FromResult(job);
    }

    public Task<List<Job>> GetRecruiterJobsAsync(int recruiterId)
    {
        var jobs = _jobs.Where(j => j.RecruiterId == recruiterId)
                       .OrderByDescending(j => j.UpdatedAt)
                       .ToList();
        
        foreach (var job in jobs)
        {
            job.Recruiter = _users.FirstOrDefault(u => u.Id == job.RecruiterId);
            job.HiringManager = _users.FirstOrDefault(u => u.Id == job.HiringManagerId);
        }
        
        return Task.FromResult(jobs);
    }

    #endregion

    #region Операції Hiring Manager

    public Task<Job> ApproveJobAsync(int jobId, int hiringManagerId, string? comment)
    {
        var job = _jobs.FirstOrDefault(j => j.Id == jobId);
        if (job == null)
            throw new InvalidOperationException("Вакансію не знайдено");

        if (job.Status != JobStatus.PendingApproval)
            throw new InvalidOperationException("Неможливо погодити вакансію в поточному статусі");

        if (job.HiringManagerId != hiringManagerId)
            throw new UnauthorizedAccessException("Ви не маєте прав для погодження цієї вакансії");

        job.Status = JobStatus.Open;
        job.ApprovalComment = comment;
        job.UpdatedAt = DateTime.UtcNow;
        job.PublishedAt = DateTime.UtcNow;

        AddAuditLog(jobId, hiringManagerId, "Approved", 
            "Вакансію погоджено і опубліковано", 
            JobStatus.PendingApproval.ToString(), 
            JobStatus.Open.ToString(), 
            comment);

        return Task.FromResult(job);
    }

    public Task<Job> RejectJobAsync(int jobId, int hiringManagerId, string comment)
    {
        var job = _jobs.FirstOrDefault(j => j.Id == jobId);
        if (job == null)
            throw new InvalidOperationException("Вакансію не знайдено");

        if (job.Status != JobStatus.PendingApproval)
            throw new InvalidOperationException("Неможливо відхилити вакансію в поточному статусі");

        if (job.HiringManagerId != hiringManagerId)
            throw new UnauthorizedAccessException("Ви не маєте прав для відхилення цієї вакансії");

        job.Status = JobStatus.Cancelled;
        job.ApprovalComment = comment;
        job.UpdatedAt = DateTime.UtcNow;
        job.ClosedAt = DateTime.UtcNow;

        AddAuditLog(jobId, hiringManagerId, "Rejected", 
            "Вакансію відхилено", 
            JobStatus.PendingApproval.ToString(), 
            JobStatus.Cancelled.ToString(), 
            comment);

        return Task.FromResult(job);
    }

    public Task<Job> RequestRevisionAsync(int jobId, int hiringManagerId, string comment)
    {
        var job = _jobs.FirstOrDefault(j => j.Id == jobId);
        if (job == null)
            throw new InvalidOperationException("Вакансію не знайдено");

        if (job.Status != JobStatus.PendingApproval)
            throw new InvalidOperationException("Неможливо повернути на доопрацювання вакансію в поточному статусі");

        if (job.HiringManagerId != hiringManagerId)
            throw new UnauthorizedAccessException("Ви не маєте прав для цієї операції");

        job.Status = JobStatus.NeedsRevision;
        job.ApprovalComment = comment;
        job.UpdatedAt = DateTime.UtcNow;

        AddAuditLog(jobId, hiringManagerId, "RequestedRevision", 
            "Вакансію повернуто на доопрацювання", 
            JobStatus.PendingApproval.ToString(), 
            JobStatus.NeedsRevision.ToString(), 
            comment);

        return Task.FromResult(job);
    }

    public Task<List<Job>> GetJobsForApprovalAsync(int hiringManagerId)
    {
        var jobs = _jobs.Where(j => j.HiringManagerId == hiringManagerId && 
                                   j.Status == JobStatus.PendingApproval)
                       .OrderByDescending(j => j.UpdatedAt)
                       .ToList();
        
        foreach (var job in jobs)
        {
            job.Recruiter = _users.FirstOrDefault(u => u.Id == job.RecruiterId);
            job.HiringManager = _users.FirstOrDefault(u => u.Id == job.HiringManagerId);
        }
        
        return Task.FromResult(jobs);
    }

    public Task<List<Job>> GetHiringManagerJobsAsync(int hiringManagerId)
    {
        var jobs = _jobs.Where(j => j.HiringManagerId == hiringManagerId)
                       .OrderByDescending(j => j.UpdatedAt)
                       .ToList();
        
        foreach (var job in jobs)
        {
            job.Recruiter = _users.FirstOrDefault(u => u.Id == job.RecruiterId);
            job.HiringManager = _users.FirstOrDefault(u => u.Id == job.HiringManagerId);
        }
        
        return Task.FromResult(jobs);
    }

    #endregion

    #region Управління статусом

    public Task<Job> CloseJobAsync(int jobId, int userId, JobStatus closureStatus, string? comment)
    {
        var job = _jobs.FirstOrDefault(j => j.Id == jobId);
        if (job == null)
            throw new InvalidOperationException("Вакансію не знайдено");

        if (closureStatus != JobStatus.Hired && closureStatus != JobStatus.Cancelled)
            throw new InvalidOperationException("Невірний статус закриття");

        job.Status = closureStatus;
        job.ClosedAt = DateTime.UtcNow;
        job.UpdatedAt = DateTime.UtcNow;

        AddAuditLog(jobId, userId, "Closed", 
            $"Вакансію закрито зі статусом {closureStatus}", 
            job.Status.ToString(), 
            closureStatus.ToString(), 
            comment);

        return Task.FromResult(job);
    }

    public Task<Job> PutOnHoldAsync(int jobId, int userId, string? reason)
    {
        var job = _jobs.FirstOrDefault(j => j.Id == jobId);
        if (job == null)
            throw new InvalidOperationException("Вакансію не знайдено");

        if (job.Status != JobStatus.Open)
            throw new InvalidOperationException("Призупинити можна тільки відкриті вакансії");

        var oldStatus = job.Status;
        job.Status = JobStatus.OnHold;
        job.UpdatedAt = DateTime.UtcNow;

        AddAuditLog(jobId, userId, "OnHold", 
            "Пошук за вакансією призупинено", 
            oldStatus.ToString(), 
            JobStatus.OnHold.ToString(), 
            reason);

        return Task.FromResult(job);
    }

    public Task<Job> ReopenJobAsync(int jobId, int userId)
    {
        var job = _jobs.FirstOrDefault(j => j.Id == jobId);
        if (job == null)
            throw new InvalidOperationException("Вакансію не знайдено");

        if (job.Status != JobStatus.OnHold)
            throw new InvalidOperationException("Відновити можна тільки призупинені вакансії");

        job.Status = JobStatus.Open;
        job.UpdatedAt = DateTime.UtcNow;

        AddAuditLog(jobId, userId, "Reopened", 
            "Пошук за вакансією відновлено", 
            JobStatus.OnHold.ToString(), 
            JobStatus.Open.ToString());

        return Task.FromResult(job);
    }

    #endregion

    #region Аналітика

    public Task<Dictionary<string, object>> GetJobMetricsAsync(int jobId)
    {
        var job = _jobs.FirstOrDefault(j => j.Id == jobId);
        if (job == null)
            throw new InvalidOperationException("Вакансію не знайдено");

        var daysOpen = job.PublishedAt.HasValue 
            ? (DateTime.UtcNow - job.PublishedAt.Value).Days 
            : 0;

        var metrics = new Dictionary<string, object>
        {
            { "JobId", job.Id },
            { "Status", job.Status.ToString() },
            { "DaysOpen", daysOpen },
            { "ApplicantCount", job.ApplicantCount },
            { "Priority", job.Priority.ToString() },
            { "CreatedAt", job.CreatedAt },
            { "PublishedAt", job.PublishedAt },
            { "ClosedAt", job.ClosedAt }
        };

        return Task.FromResult(metrics);
    }

    public Task<Dictionary<string, object>> GetRecruiterDashboardAsync(int recruiterId)
    {
        var recruiterJobs = _jobs.Where(j => j.RecruiterId == recruiterId).ToList();
        
        var dashboard = new Dictionary<string, object>
        {
            { "TotalJobs", recruiterJobs.Count },
            { "DraftJobs", recruiterJobs.Count(j => j.Status == JobStatus.Draft) },
            { "PendingApproval", recruiterJobs.Count(j => j.Status == JobStatus.PendingApproval) },
            { "OpenJobs", recruiterJobs.Count(j => j.Status == JobStatus.Open) },
            { "OnHoldJobs", recruiterJobs.Count(j => j.Status == JobStatus.OnHold) },
            { "ClosedJobs", recruiterJobs.Count(j => j.Status == JobStatus.Hired || j.Status == JobStatus.Cancelled) },
            { "NeedsRevision", recruiterJobs.Count(j => j.Status == JobStatus.NeedsRevision) },
            { "TotalApplicants", recruiterJobs.Sum(j => j.ApplicantCount) }
        };

        return Task.FromResult(dashboard);
    }

    public Task<Dictionary<string, object>> GetHiringManagerDashboardAsync(int hiringManagerId)
    {
        var managerJobs = _jobs.Where(j => j.HiringManagerId == hiringManagerId).ToList();
        
        var dashboard = new Dictionary<string, object>
        {
            { "TotalJobs", managerJobs.Count },
            { "PendingApproval", managerJobs.Count(j => j.Status == JobStatus.PendingApproval) },
            { "ApprovedJobs", managerJobs.Count(j => j.Status == JobStatus.Open) },
            { "OnHoldJobs", managerJobs.Count(j => j.Status == JobStatus.OnHold) },
            { "ClosedJobs", managerJobs.Count(j => j.Status == JobStatus.Hired || j.Status == JobStatus.Cancelled) },
            { "TotalApplicants", managerJobs.Sum(j => j.ApplicantCount) }
        };

        return Task.FromResult(dashboard);
    }

    #endregion

    #region Допоміжні методи

    private void AddAuditLog(int jobId, int userId, string action, string description, 
        string? oldValue = null, string? newValue = null, string? comment = null)
    {
        var log = new JobAuditLog
        {
            Id = _nextAuditLogId++,
            JobId = jobId,
            UserId = userId,
            Action = action,
            Description = description,
            OldValue = oldValue,
            NewValue = newValue,
            Comment = comment,
            CreatedAt = DateTime.UtcNow
        };
        
        _auditLogs.Add(log);
    }

    private void InitializeSampleData()
    {
        // Створення тестових користувачів
        _users.Add(new User 
        { 
            Id = 1, 
            FirstName = "Олена", 
            LastName = "Іваненко", 
            Email = "olena.ivanenko@hireflow.com",
            Role = UserRole.Recruiter,
            Department = "HR"
        });
        
        _users.Add(new User 
        { 
            Id = 2, 
            FirstName = "Андрій", 
            LastName = "Петренко", 
            Email = "andriy.petrenko@hireflow.com",
            Role = UserRole.HiringManager,
            Department = "Engineering"
        });
        
        _users.Add(new User 
        { 
            Id = 3, 
            FirstName = "Марія", 
            LastName = "Коваленко", 
            Email = "maria.kovalenko@hireflow.com",
            Role = UserRole.Recruiter,
            Department = "HR"
        });
        
        _users.Add(new User 
        { 
            Id = 4, 
            FirstName = "Дмитро", 
            LastName = "Шевченко", 
            Email = "dmytro.shevchenko@hireflow.com",
            Role = UserRole.HiringManager,
            Department = "Product"
        });

        // Створення тестових вакансій
        var job1 = new Job
        {
            Id = _nextJobId++,
            Title = "Senior .NET Developer",
            Description = "Розробка та підтримка enterprise-додатків на .NET",
            Requirements = "5+ років досвіду з C#, ASP.NET Core, Entity Framework",
            TechnicalStack = "C#, .NET 8, ASP.NET Core, SQL Server, Azure",
            SalaryMin = 80000,
            SalaryMax = 120000,
            SalaryCurrency = "UAH",
            Department = "Engineering",
            Location = "Київ / Remote",
            Priority = JobPriority.High,
            Status = JobStatus.Open,
            RecruiterId = 1,
            HiringManagerId = 2,
            CreatedAt = DateTime.UtcNow.AddDays(-10),
            PublishedAt = DateTime.UtcNow.AddDays(-5),
            ApplicantCount = 15
        };
        _jobs.Add(job1);
        
        var job2 = new Job
        {
            Id = _nextJobId++,
            Title = "Product Manager",
            Description = "Управління продуктовою розробкою",
            Requirements = "3+ років досвіду в Product Management",
            TechnicalStack = "Agile, Scrum, JIRA, Analytics",
            SalaryMin = 60000,
            SalaryMax = 90000,
            SalaryCurrency = "UAH",
            Department = "Product",
            Location = "Київ",
            Priority = JobPriority.Medium,
            Status = JobStatus.PendingApproval,
            RecruiterId = 3,
            HiringManagerId = 4,
            CreatedAt = DateTime.UtcNow.AddDays(-3),
            ApplicantCount = 0
        };
        _jobs.Add(job2);
        
        var job3 = new Job
        {
            Id = _nextJobId++,
            Title = "Junior Frontend Developer",
            Description = "Розробка UI/UX для веб-додатків",
            Requirements = "1+ рік досвіду з React або Angular",
            TechnicalStack = "React, TypeScript, HTML, CSS, JavaScript",
            SalaryMin = 30000,
            SalaryMax = 45000,
            SalaryCurrency = "UAH",
            Department = "Engineering",
            Location = "Remote",
            Priority = JobPriority.Low,
            Status = JobStatus.Draft,
            RecruiterId = 1,
            HiringManagerId = 2,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            ApplicantCount = 0
        };
        _jobs.Add(job3);
    }

    #endregion
}
