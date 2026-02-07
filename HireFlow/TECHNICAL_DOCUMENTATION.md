# Технічна документація HireFlow

## Архітектура системи

### Патерни проектування

#### 1. Service Layer Pattern
Бізнес-логіка винесена в окремі сервіси:
- `IJobService` / `JobService` - управління вакансіями
- `IUserService` / `UserService` - управління користувачами

#### 2. Repository Pattern (In-Memory)
Використовується In-Memory сховище для демонстрації, але структура дозволяє легко замінити на реальну БД.

#### 3. Dependency Injection
Всі сервіси реєструються через DI контейнер ASP.NET Core.

### Діаграма компонентів

```
???????????????????????????????????????????????????????????????
?                         Presentation Layer                   ?
?  ???????????????????              ???????????????????       ?
?  ?  Recruiter      ?              ?  Hiring Manager ?       ?
?  ?  Pages          ?              ?  Pages          ?       ?
?  ?  - Dashboard    ?              ?  - Dashboard    ?       ?
?  ?  - CreateJob    ?              ?  - ReviewJob    ?       ?
?  ?  - EditJob      ?              ?  - ViewJob      ?       ?
?  ?  - ViewJob      ?              ?                 ?       ?
?  ???????????????????              ???????????????????       ?
??????????????????????????????????????????????????????????????
            ?                              ?
            ????????????????????????????????
                           ?
????????????????????????????????????????????????????????????????
?                     Service Layer                             ?
?  ???????????????????????????????????????????????????????     ?
?  ?  IJobService                                        ?     ?
?  ?  - CreateJobAsync()                                 ?     ?
?  ?  - UpdateJobAsync()                                 ?     ?
?  ?  - ApproveJobAsync()                                ?     ?
?  ?  - RejectJobAsync()                                 ?     ?
?  ?  - RequestRevisionAsync()                           ?     ?
?  ?  - GetJobMetricsAsync()                             ?     ?
?  ???????????????????????????????????????????????????????     ?
?  ???????????????????????????????????????????????????????     ?
?  ?  IUserService                                       ?     ?
?  ?  - GetUserByIdAsync()                               ?     ?
?  ?  - GetUsersByRoleAsync()                            ?     ?
?  ???????????????????????????????????????????????????????     ?
?????????????????????????????????????????????????????????????????
                            ?
?????????????????????????????????????????????????????????????????
?                      Data Layer                               ?
?  ???????????????????????????????????????????????????????     ?
?  ?  In-Memory Storage (List<Job>, List<User>)          ?     ?
?  ?  - _jobs                                             ?     ?
?  ?  - _users                                            ?     ?
?  ?  - _auditLogs                                        ?     ?
?  ???????????????????????????????????????????????????????     ?
?????????????????????????????????????????????????????????????????
```

## Моделі даних

### Job (Вакансія)

```csharp
public class Job
{
    public int Id { get; set; }
    public string Title { get; set; }                  // Назва посади
    public string Description { get; set; }            // Опис обов'язків
    public string Requirements { get; set; }           // Вимоги та кваліфікація
    public string TechnicalStack { get; set; }         // Технологічний стек
    public decimal? SalaryMin { get; set; }            // Мінімальна зарплата
    public decimal? SalaryMax { get; set; }            // Максимальна зарплата
    public string SalaryCurrency { get; set; }         // Валюта (UAH, USD, EUR)
    public string Department { get; set; }             // Відділ
    public string Location { get; set; }               // Локація
    public string EmploymentType { get; set; }         // Тип зайнятості
    public JobPriority Priority { get; set; }          // Пріоритет
    public JobStatus Status { get; set; }              // Поточний статус
    public int RecruiterId { get; set; }               // ID рекрутера
    public int HiringManagerId { get; set; }           // ID Hiring Manager
    public DateTime CreatedAt { get; set; }            // Дата створення
    public DateTime UpdatedAt { get; set; }            // Дата оновлення
    public DateTime? PublishedAt { get; set; }         // Дата публікації
    public DateTime? ClosedAt { get; set; }            // Дата закриття
    public string? ApprovalComment { get; set; }       // Коментар HM
    public int ApplicantCount { get; set; }            // Кількість кандидатів
    public List<JobAuditLog> AuditLogs { get; set; }   // Історія змін
}
```

### JobStatus (Статуси вакансії)

```csharp
public enum JobStatus
{
    Draft,              // Чернетка - початковий стан
    PendingApproval,    // Очікує погодження від HM
    NeedsRevision,      // Потрібна доробка
    Open,               // Відкрита - погоджена та опублікована
    OnHold,             // Пошук призупинено
    Hired,              // Закрита - кандидата найнято
    Cancelled           // Вакансія скасована
}
```

### JobPriority (Пріоритети)

```csharp
public enum JobPriority
{
    Low,        // Низька
    Medium,     // Середня
    High,       // Висока
    Critical    // Критична
}
```

### JobAuditLog (Історія змін)

```csharp
public class JobAuditLog
{
    public int Id { get; set; }
    public int JobId { get; set; }                     // ID вакансії
    public int UserId { get; set; }                    // Хто виконав дію
    public string Action { get; set; }                 // Тип дії
    public string Description { get; set; }            // Опис дії
    public string? OldValue { get; set; }              // Попереднє значення
    public string? NewValue { get; set; }              // Нове значення
    public string? Comment { get; set; }               // Коментар користувача
    public DateTime CreatedAt { get; set; }            // Дата та час
}
```

### User (Користувач)

```csharp
public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; }              // Ім'я
    public string LastName { get; set; }               // Прізвище
    public string Email { get; set; }                  // Email
    public UserRole Role { get; set; }                 // Роль
    public string? Department { get; set; }            // Відділ
    public string FullName { get; set; }               // Повне ім'я
    public DateTime CreatedAt { get; set; }            // Дата створення
    public bool IsActive { get; set; }                 // Активний
}
```

### UserRole (Ролі користувачів)

```csharp
public enum UserRole
{
    Recruiter,          // Рекрутер
    HiringManager,      // Hiring Manager
    Admin               // Адміністратор (для майбутнього)
}
```

## API сервісів

### IJobService

#### Методи отримання даних:
```csharp
Task<Job?> GetJobByIdAsync(int jobId);
Task<List<Job>> GetAllJobsAsync();
Task<List<Job>> GetRecruiterJobsAsync(int recruiterId);
Task<List<Job>> GetJobsForApprovalAsync(int hiringManagerId);
Task<List<Job>> GetHiringManagerJobsAsync(int hiringManagerId);
```

#### Методи створення та оновлення:
```csharp
Task<Job> CreateJobAsync(Job job, int recruiterId);
Task<Job> UpdateJobAsync(Job job, int userId);
Task<Job> SubmitForApprovalAsync(int jobId, int recruiterId);
Task<Job> PublishJobAsync(int jobId, int recruiterId);
```

#### Методи погодження (Hiring Manager):
```csharp
Task<Job> ApproveJobAsync(int jobId, int hiringManagerId, string? comment);
Task<Job> RejectJobAsync(int jobId, int hiringManagerId, string comment);
Task<Job> RequestRevisionAsync(int jobId, int hiringManagerId, string comment);
```

#### Методи управління статусом:
```csharp
Task<Job> CloseJobAsync(int jobId, int userId, JobStatus closureStatus, string? comment);
Task<Job> PutOnHoldAsync(int jobId, int userId, string? reason);
Task<Job> ReopenJobAsync(int jobId, int userId);
```

#### Методи метрик та аналітики:
```csharp
Task<Dictionary<string, object>> GetJobMetricsAsync(int jobId);
Task<Dictionary<string, object>> GetRecruiterDashboardAsync(int recruiterId);
Task<Dictionary<string, object>> GetHiringManagerDashboardAsync(int hiringManagerId);
```

## Workflow станів вакансії

### Діаграма переходів станів

```
                    ???????????
                    ?  START  ?
                    ???????????
                         ?
                    CreateJob()
                         ?
                         ?
                    ???????????
              ???????  Draft  ???????
              ?     ???????????     ?
              ?          ?          ?
  RequestRevision()   UpdateJob() ?
              ?          ?          ?
              ?    SubmitForApproval()
              ?          ?          ?
              ?          ?          ?
              ?  ????????????????  ?
              ????PendingApproval????
                 ????????????????
                        ?
           ???????????????????????????
           ?            ?            ?
      Approve()    RequestRevision() Reject()
           ?            ?            ?
           ?            ?            ?
      ??????????  ???????????? ????????????
      ?  Open  ?  ?  Needs   ? ?Cancelled ?
      ?        ?  ? Revision ? ????????????
      ??????????  ????????????
          ?
    ?????????????
    ?           ?
PutOnHold() CloseJob()
    ?           ?
    ?           ?
??????????  ??????????
? OnHold ?  ? Hired  ?
??????????  ??????????
    ?
 Reopen()
    ?
    ????????
```

### Правила переходів

| Поточний статус | Дозволені дії | Новий статус | Хто може виконати |
|----------------|---------------|--------------|-------------------|
| Draft | SubmitForApproval | PendingApproval | Recruiter |
| Draft | UpdateJob | Draft | Recruiter |
| PendingApproval | Approve | Open | Hiring Manager |
| PendingApproval | Reject | Cancelled | Hiring Manager |
| PendingApproval | RequestRevision | NeedsRevision | Hiring Manager |
| NeedsRevision | UpdateJob | NeedsRevision | Recruiter |
| NeedsRevision | SubmitForApproval | PendingApproval | Recruiter |
| Open | PutOnHold | OnHold | Recruiter |
| Open | CloseJob (Hired) | Hired | Recruiter |
| Open | CloseJob (Cancelled) | Cancelled | Recruiter |
| OnHold | Reopen | Open | Recruiter |

## Audit Log - Типи дій

| Action | Description | Коли виникає |
|--------|-------------|--------------|
| Created | Вакансію створено | При CreateJobAsync() |
| Updated | Вакансію оновлено | При UpdateJobAsync() |
| SubmittedForApproval | Відправлено на погодження | При SubmitForApprovalAsync() |
| Approved | Вакансію погоджено | При ApproveJobAsync() |
| Rejected | Вакансію відхилено | При RejectJobAsync() |
| RequestedRevision | Потрібна доробка | При RequestRevisionAsync() |
| Published | Вакансію опубліковано | При PublishJobAsync() |
| OnHold | Пошук призупинено | При PutOnHoldAsync() |
| Reopened | Пошук відновлено | При ReopenJobAsync() |
| Closed | Вакансію закрито | При CloseJobAsync() |

## Метрики Dashboard

### Recruiter Dashboard
```json
{
  "TotalJobs": 15,              // Всього вакансій
  "DraftJobs": 3,               // В чернетках
  "PendingApproval": 2,         // На погодженні
  "OpenJobs": 8,                // Відкритих
  "OnHoldJobs": 1,              // Призупинених
  "ClosedJobs": 1,              // Закритих
  "NeedsRevision": 0,           // На доробці
  "TotalApplicants": 127        // Всього кандидатів
}
```

### Hiring Manager Dashboard
```json
{
  "TotalJobs": 20,              // Всього вакансій
  "PendingApproval": 3,         // Очікують погодження
  "ApprovedJobs": 15,           // Погоджених
  "OnHoldJobs": 1,              // Призупинених
  "ClosedJobs": 1,              // Закритих
  "TotalApplicants": 245        // Всього кандидатів
}
```

## Налаштування та конфігурація

### appsettings.json (приклад розширення)

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "HireFlow": {
    "PageSize": 10,
    "MaxApplicants": 1000,
    "AutoCloseAfterDays": 90,
    "NotificationsEnabled": true,
    "EmailSettings": {
      "SmtpServer": "smtp.example.com",
      "SmtpPort": 587,
      "FromEmail": "noreply@hireflow.com"
    }
  }
}
```

### Program.cs - Реєстрація сервісів

```csharp
var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorPages();

// Реєстрація HireFlow сервісів
builder.Services.AddSingleton<IJobService, JobService>();
builder.Services.AddSingleton<IUserService, UserService>();

// Для використання з реальною БД:
// builder.Services.AddDbContext<HireFlowDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// builder.Services.AddScoped<IJobService, JobServiceWithDb>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
```

## Безпека

### Поточна реалізація (Demo)
- Симуляція користувачів (hardcoded ID)
- Немає автентифікації
- Перевірка прав доступу на рівні PageModel

### Рекомендації для Production

1. **Автентифікація:**
```csharp
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });
```

2. **Авторизація:**
```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireRecruiterRole", 
        policy => policy.RequireRole("Recruiter"));
    options.AddPolicy("RequireHiringManagerRole", 
        policy => policy.RequireRole("HiringManager"));
});
```

3. **HTTPS:**
```csharp
app.UseHsts();
app.UseHttpsRedirection();
```

4. **CSRF Protection:**
- Вже включено в Razor Pages через AntiForgery tokens

## Тестування

### Unit Tests (приклад структури)

```csharp
public class JobServiceTests
{
    [Fact]
    public async Task CreateJob_ShouldSetStatusToDraft()
    {
        // Arrange
        var service = new JobService();
        var job = new Job { Title = "Test Job" };
        
        // Act
        var result = await service.CreateJobAsync(job, recruiterId: 1);
        
        // Assert
        Assert.Equal(JobStatus.Draft, result.Status);
    }
    
    [Fact]
    public async Task ApproveJob_ShouldChangeStatusToOpen()
    {
        // Arrange & Act & Assert
        // ...
    }
}
```

### Integration Tests

```csharp
public class RecruiterDashboardTests : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Dashboard_ReturnsSuccessStatusCode()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Act
        var response = await client.GetAsync("/Recruiter/Dashboard");
        
        // Assert
        response.EnsureSuccessStatusCode();
    }
}
```

## Performance Considerations

### Оптимізації для Production

1. **Caching:**
```csharp
builder.Services.AddMemoryCache();
builder.Services.AddResponseCaching();
```

2. **Pagination:**
```csharp
public Task<PagedResult<Job>> GetJobsPagedAsync(int page, int pageSize);
```

3. **Async/Await:**
- Всі методи сервісів асинхронні
- Використання `Task<T>` для I/O операцій

4. **Database Indexes (для SQL):**
```sql
CREATE INDEX IX_Jobs_Status ON Jobs(Status);
CREATE INDEX IX_Jobs_RecruiterId ON Jobs(RecruiterId);
CREATE INDEX IX_Jobs_HiringManagerId ON Jobs(HiringManagerId);
```

## Міграція на реальну БД

### Entity Framework Core Integration

1. Встановити пакети:
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

2. Створити DbContext:
```csharp
public class HireFlowDbContext : DbContext
{
    public DbSet<Job> Jobs { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<JobAuditLog> JobAuditLogs { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Конфігурація моделей
    }
}
```

3. Створити міграції:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Troubleshooting

### Поширені проблеми

1. **Помилка "The name 'JobStatus' does not exist"**
   - Перевірте наявність `@using HireFlow.Models` в `_ViewImports.cshtml`

2. **404 при переході на Dashboard**
   - Перевірте правильність routes в `@page` директиві

3. **TempData не передається між сторінками**
   - Переконайтесь що `app.UseSession()` додано в Program.cs

## Подальший розвиток

### Roadmap

**Версія 2.0:**
- [ ] Інтеграція з Entity Framework Core
- [ ] ASP.NET Core Identity для автентифікації
- [ ] Email notifications
- [ ] File uploads для резюме

**Версія 3.0:**
- [ ] Full ATS functionality (Applicant Tracking System)
- [ ] Calendar integration для interviews
- [ ] Advanced reporting та analytics
- [ ] API для інтеграцій

**Версія 4.0:**
- [ ] AI-powered candidate matching
- [ ] Integration з LinkedIn, Indeed
- [ ] Mobile app (Xamarin/MAUI)
- [ ] Multi-language support
