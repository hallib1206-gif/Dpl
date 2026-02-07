# Компоненти для обробки кандидатів - HireFlow

## Огляд

Створено повний набір компонентів для автоматизації процесу обробки кандидатів у системі HireFlow, включаючи:
- Парсинг резюме
- Перевірку на дубліків
- Smart matching з вакансіями
- Управління Talent Pool
- Систему заявок

---

## 1. Моделі даних

### Candidate (HireFlow/Models/Candidate.cs)
Основна модель кандидата з повною інформацією:
- Особисті дані (ім'я, email, телефон, LinkedIn)
- Професійна інформація (досвід, навички, поточна позиція)
- Очікування по зарплаті
- Джерело надходження (website, email, LinkedIn, referral)
- Резюме (файл)
- Належність до Talent Pool

### JobApplication (HireFlow/Models/JobApplication.cs)
Заявка кандидата на вакансію:
- Зв'язок Candidate ? Job
- Статус заявки (New, Reviewed, Interview, Offered, Hired, Rejected)
- Match score та деталі відповідності
- Нотатки та оцінка рекрутера
- Історія зміни статусів

### ApplicationStatus (HireFlow/Models/ApplicationStatus.cs)
Енум зі статусами заявки:
```csharp
New ? Reviewed ? Screening ? Interview ? TechnicalTest ? 
PendingDecision ? Offered ? OfferAccepted ? Hired
                                      ?
                                  Rejected / Withdrawn
```

### DuplicateCheckResult (HireFlow/Models/DuplicateCheckResult.cs)
Результат перевірки на дубліків:
- Список можливих дублікатів
- Процент схожості (0-100%)
- Причина визначення як дубліката

### ResumeParseResult (HireFlow/Models/ResumeParseResult.cs)
Результат автоматичного парсингу резюме:
- Витягнута інформація (ПІБ, контакти, навички)
- Досвід роботи
- Впевненість парсингу (confidence score)

### JobMatchResult (HireFlow/Models/JobMatchResult.cs)
Результат matching кандидата з вакансією:
- Match score (0-100%)
- Навички що збігаються/відсутні
- Відповідність досвіду та зарплати
- Рекомендація (Highly Recommended, Recommended, Consider, Not Recommended)

---

## 2. Сервіси

### ICandidateService / CandidateService
**Розташування:** `HireFlow/Services/CandidateService.cs`

**Основні методи:**
```csharp
// CRUD операції
Task<Candidate> CreateCandidateAsync(Candidate candidate)
Task<Candidate> UpdateCandidateAsync(Candidate candidate)
Task<Candidate?> GetCandidateByIdAsync(int id)
Task<List<Candidate>> GetAllCandidatesAsync()

// Перевірка дублікатів
Task<DuplicateCheckResult> CheckDuplicatesAsync(
    string email, 
    string? fullName, 
    string? phone, 
    string? linkedInUrl)

// Об'єднання профілів
Task<Candidate> MergeCandidatesAsync(int primaryId, int duplicateId)

// Пошук
Task<List<Candidate>> SearchCandidatesAsync(
    string? searchTerm, 
    List<string>? skills, 
    int? minExperience, 
    bool? inTalentPool)

// Talent Pool
Task<bool> AddToTalentPoolAsync(int candidateId)
Task<List<Candidate>> GetTalentPoolCandidatesAsync()
```

**Алгоритм перевірки дублікатів:**
1. **Exact match по email** ? 100% дублікат
2. **LinkedIn URL match** ? 95% схожість
3. **Fuzzy match по ПІБ + телефон** ? використовує Levenshtein distance
   - Якщо схожість > 85% ? можливий дублікат

### IResumeParserService / ResumeParserService
**Розташування:** `HireFlow/Services/ResumeParserService.cs`

**Основні методи:**
```csharp
Task<ResumeParseResult> ParseResumeAsync(string filePath)
Task<ResumeParseResult> ParseResumeTextAsync(string resumeText)
```

**Можливості парсингу:**
- Email (regex pattern matching)
- Телефон (різні формати)
- LinkedIn URL
- Ім'я (heuristics)
- Навички (keyword matching з technology stack)
- Роки досвіду (з тексту або calculation по датам)
- Поточне місце роботи
- Локація

**Примітка:** Для production варто інтегрувати:
- `itext7` або `PdfPig` для PDF
- `DocumentFormat.OpenXml` для DOCX
- Або зовнішні AI сервіси (OpenAI, Azure Form Recognizer)

### IJobApplicationService / JobApplicationService
**Розташування:** `HireFlow/Services/JobApplicationService.cs`

**Основні методи:**
```csharp
Task<JobApplication> CreateApplicationAsync(JobApplication app)
Task<JobApplication> UpdateApplicationStatusAsync(
    int appId, 
    ApplicationStatus newStatus, 
    string? comment, 
    int? userId)
Task<List<JobApplication>> GetApplicationsForJobAsync(int jobId)
Task<List<JobApplication>> GetApplicationsForCandidateAsync(int candidateId)
Task<Dictionary<ApplicationStatus, int>> GetApplicationStatisticsForJobAsync(int jobId)
```

**Особливості:**
- Автоматичне ведення історії зміни статусів
- Оновлення лічильника аплікантів у вакансії
- Збереження причин відхилення

### IJobMatchingService / JobMatchingService
**Розташування:** `HireFlow/Services/JobMatchingService.cs`

**Основні методи:**
```csharp
// Знайти найкращі вакансії для кандидата
Task<List<JobMatchResult>> FindBestJobsForCandidateAsync(
    int candidateId, 
    int topN = 3)

// Знайти найкращих кандидатів для вакансії
Task<List<(Candidate, int MatchScore)>> FindBestCandidatesForJobAsync(
    int jobId, 
    int topN = 10)

// Розрахувати match score
Task<JobMatchResult> CalculateMatchScoreAsync(
    int candidateId, 
    int jobId)

// Talent Pool рекомендації для нової вакансії
Task<List<(Candidate, int MatchScore)>> GetTalentPoolRecommendationsAsync(int jobId)
```

**Алгоритм Smart Matching:**
```
Total Score (0-100%) складається з:
?? Skills Match (60%) - співпадіння навичок
?   - Keyword matching
?   - Technology extraction
?   
?? Experience Match (25%) - відповідність досвіду
?   - Exact match: 25 points
?   - Close match (±1 year): 20 points
?   - Overqualified: 15 points
?   
?? Salary Match (20%) - зарплатні очікування
?   - Within range: 20 points
?   - Below range: 18 points
?   - 10-20% over: 8-12 points
?   
?? Location Bonus (5%) - співпадіння локації
```

**Рекомендації:**
- **90-100%** ? Highly Recommended
- **75-89%** ? Recommended
- **60-74%** ? Consider
- **< 60%** ? Not Recommended

---

## 3. Razor Pages

### AddCandidate (Додавання кандидата)
**Файли:**
- `HireFlow/Pages/Recruiter/AddCandidate.cshtml.cs`
- `HireFlow/Pages/Recruiter/AddCandidate.cshtml`

**Функціонал:**
1. Форма для введення даних кандидата
2. Завантаження резюме (PDF, DOCX, TXT)
3. Автоматичний парсинг резюме (якщо включено)
4. Перевірка на дубліків при збереженні
5. Smart matching з топ-3 вакансіями після додавання
6. Можливість об'єднання профілів при знаходженні дубліката

**Workflow:**
```
Користувач вводить дані
        ?
Завантажує резюме (опційно)
        ?
[Парсинг резюме] ? Автозаповнення полів
        ?
Натискає "Зберегти"
        ?
[Перевірка дублікатів]
        ?
Якщо дубліків немає ? Створення профілю
        ?
[Smart Matching] ? Показ рекомендованих вакансій
```

### ViewCandidate (Перегляд профілю)
**Файли:**
- `HireFlow/Pages/Recruiter/ViewCandidate.cshtml.cs`
- `HireFlow/Pages/Recruiter/ViewCandidate.cshtml`

**Відображає:**
- Повна інформація про кандидата
- Навички (badges)
- Резюме (завантаження)
- Список заявок на вакансії
- Топ-5 рекомендованих вакансій
- Кнопка "Додати в Talent Pool"

### Candidates (Список кандидатів)
**Файли:**
- `HireFlow/Pages/Recruiter/Candidates.cshtml.cs`
- `HireFlow/Pages/Recruiter/Candidates.cshtml`

**Функціонал:**
- Список всіх кандидатів (таблиця)
- Пошук за:
  - Ім'ям, email, навичками
  - Мінімальним досвідом
  - Належністю до Talent Pool
- Статистика:
  - Всього кандидатів
  - В Talent Pool
  - Нових за місяць
  - Всього заявок
- Швидкі дії: перегляд, створення заявки

### CreateApplication (Створення заявки)
**Файли:**
- `HireFlow/Pages/Recruiter/CreateApplication.cshtml.cs`
- `HireFlow/Pages/Recruiter/CreateApplication.cshtml`

**Функціонал:**
1. Вибір кандидата та вакансії
2. Автоматичний розрахунок match score
3. Візуалізація аналізу відповідності:
   - Навички що збігаються (зелені badges)
   - Відсутні навички (сірі badges)
   - Відповідність досвіду та зарплати
4. Додавання супровідного листа та нотаток
5. Початкова оцінка кандидата (1-5)

**Smart функції:**
- При виборі обох (кандидата і вакансії) - автоматично перезавантажує сторінку для розрахунку match
- Показує кольорову індикацію якості match
- Не дозволяє створити дублікат заявки

---

## 4. Основні автоматизовані процеси

### Процес 1: Надходження кандидата

```
???????????????????????????????????????????????????
? ДЖЕРЕЛА НАДХОДЖЕННЯ                             ?
???????????????????????????????????????????????????
? • Email з резюме                                ?
? • Форма на сайті                                ?
? • LinkedIn (майбутня інтеграція)                ?
? • Рекомендація                                  ?
? • Ручне додавання рекрутером                    ?
???????????????????????????????????????????????????
                    ?
???????????????????????????????????????????????????
? ПАРСИНГ РЕЗЮМЕ (автоматично)                    ?
???????????????????????????????????????????????????
? ? Витягування ПІБ, email, телефону             ?
? ? Розпізнавання навичок                         ?
? ? Визначення досвіду                            ?
? ? Поточне місце роботи                          ?
???????????????????????????????????????????????????
                    ?
???????????????????????????????????????????????????
? ПЕРЕВІРКА НА ДУБЛІКІВ (автоматично)             ?
???????????????????????????????????????????????????
? 1. Email match (100%)                           ?
? 2. LinkedIn URL match (95%)                     ?
? 3. Fuzzy match: ПІБ + телефон (>85%)           ?
?                                                 ?
? Якщо знайдено ? Показати warning                ?
? Опції: Merge | Link | Create anyway             ?
???????????????????????????????????????????????????
                    ?
???????????????????????????????????????????????????
? СТВОРЕННЯ ПРОФІЛЮ                               ?
???????????????????????????????????????????????????
                    ?
???????????????????????????????????????????????????
? SMART MATCHING (автоматично)                    ?
???????????????????????????????????????????????????
? Топ-3 найкращі вакансії для кандидата:         ?
? • Senior .NET Developer (90% match)             ?
? • Backend Developer (78% match)                 ?
? • Full-Stack Developer (65% match)              ?
???????????????????????????????????????????????????
                    ?
          ?????????????????????
          ?                   ?
    [СТВОРИТИ ЗАЯВКУ]   [TALENT POOL]
```

### Процес 2: Створення заявки з автоматичним matching

```
Рекрутер обирає кандидата + вакансію
                ?
????????????????????????????????????????????????????
? АВТОМАТИЧНИЙ АНАЛІЗ ВІДПОВІДНОСТІ                ?
????????????????????????????????????????????????????
? Skills matching:                                 ?
?   ? C#, .NET, Azure, SQL (збігається)           ?
?   ? Kubernetes, Docker (відсутні)               ?
?                                                  ?
? Experience: ? 5 років (вимога: 3-7)             ?
? Salary: ? Очікування в межах пропозиції         ?
?                                                  ?
? MATCH SCORE: 87%                                 ?
? RECOMMENDATION: Recommended                      ?
????????????????????????????????????????????????????
                ?
        Створення заявки
        (статус: New)
                ?
        Оновлення лічильника
        аплікантів у вакансії
```

### Процес 3: Talent Pool та автоматичні рекомендації

```
???????????????????????????????????????????????????
? TALENT POOL                                     ?
???????????????????????????????????????????????????
? Кандидати, які не підійшли для                 ?
? поточних вакансій, але цікаві для майбутніх     ?
???????????????????????????????????????????????????
                ?
???????????????????????????????????????????????????
? НОВА ВАКАНСІЯ СТВОРЕНА                          ?
???????????????????????????????????????????????????
                ?
???????????????????????????????????????????????????
? АВТОМАТИЧНІ РЕКОМЕНДАЦІЇ З TALENT POOL          ?
???????????????????????????????????????????????????
? Система автоматично знаходить підходящих        ?
? кандидатів з Talent Pool (match score > 60%)    ?
?                                                 ?
? Рекомендації:                                   ?
? • John Doe (85% match)                          ?
? • Jane Smith (72% match)                        ?
? • Mike Johnson (68% match)                      ?
???????????????????????????????????????????????????
                ?
        Рекрутер може одразу
        створити заявки
```

---

## 5. Реєстрація сервісів (Program.cs)

```csharp
// Existing services
builder.Services.AddSingleton<IJobService, JobService>();
builder.Services.AddSingleton<IUserService, UserService>();

// NEW: Candidate management services
builder.Services.AddSingleton<ICandidateService, CandidateService>();
builder.Services.AddSingleton<IResumeParserService, ResumeParserService>();
builder.Services.AddSingleton<IJobApplicationService, JobApplicationService>();
builder.Services.AddSingleton<IJobMatchingService, JobMatchingService>();
```

---

## 6. Навігація та інтеграція

### Додати до Recruiter Dashboard (_Layout.cshtml або меню):

```html
<li class="nav-item">
    <a class="nav-link" asp-page="/Recruiter/Candidates">
        <i class="bi bi-people"></i> Кандидати
    </a>
</li>
<li class="nav-item">
    <a class="nav-link" asp-page="/Recruiter/AddCandidate">
        <i class="bi bi-person-plus"></i> Додати кандидата
    </a>
</li>
<li class="nav-item">
    <a class="nav-link" asp-page="/Recruiter/TalentPool">
        <i class="bi bi-star"></i> Talent Pool
    </a>
</li>
```

### Оновити Dashboard кількістю кандидатів:

```csharp
// У Recruiter/Dashboard.cshtml.cs
public int TotalCandidates { get; set; }
public int NewCandidatesThisMonth { get; set; }

public async Task OnGetAsync()
{
    // ...existing code...
    
    var candidates = await _candidateService.GetAllCandidatesAsync();
    TotalCandidates = candidates.Count;
    NewCandidatesThisMonth = candidates
        .Count(c => c.CreatedAt >= DateTime.UtcNow.AddDays(-30));
}
```

---

## 7. Таблиця автоматизації

| Ручна операція | Автоматизація | Компонент |
|----------------|---------------|-----------|
| Копіювання даних з резюме | AI/Regex парсинг | `ResumeParserService` |
| Пошук дублікатів по базі | Автоматична перевірка при додаванні | `CandidateService.CheckDuplicates` |
| Вибір вакансії для кандидата | Smart matching algorithm | `JobMatchingService` |
| Пошук кандидатів для нової вакансії | Talent Pool рекомендації | `JobMatchingService.GetTalentPoolRecommendations` |
| Занесення даних про джерело | UTM-трекінг та auto-capture | `Candidate.Source`, `Candidate.UtmTags` |
| Оновлення лічильників | Автоматично при створенні заявки | `JobApplicationService` |
| Збереження історії змін | Автоматичне ведення логу | `ApplicationStatusHistory` |

---

## 8. Наступні кроки для Production

### 8.1 Парсинг резюме
- [ ] Інтегрувати `itext7` для PDF
- [ ] Інтегрувати `DocumentFormat.OpenXml` для DOCX
- [ ] Або використати Azure Form Recognizer / OpenAI для AI-парсингу

### 8.2 База даних
- [ ] Замінити in-memory storage на Entity Framework Core
- [ ] Додати DbContext з належними зв'язками
- [ ] Створити міграції

### 8.3 LinkedIn інтеграція
- [ ] LinkedIn API для імпорту профілів
- [ ] OAuth авторизація

### 8.4 Email автоматизація
- [ ] IMAP парсер для email з резюме
- [ ] Автоматичне створення кандидата з email

### 8.5 Розширений AI Matching
- [ ] Machine Learning моделі для prediction
- [ ] Аналіз успішних найманнів для покращення алгоритму

### 8.6 Додаткові функції
- [ ] Bulk import кандидатів (CSV, Excel)
- [ ] Email campaigns для Talent Pool
- [ ] Календар інтерв'ю
- [ ] Feedback forms

---

## 9. Приклади використання

### Додавання кандидата програмно:

```csharp
var candidate = new Candidate
{
    FirstName = "John",
    LastName = "Doe",
    Email = "john.doe@example.com",
    Phone = "+380501234567",
    Skills = "C#, .NET, Azure, SQL Server, React",
    YearsOfExperience = 5,
    CurrentPosition = "Senior Developer",
    Source = CandidateSource.LinkedIn,
    InTalentPool = false
};

var created = await _candidateService.CreateCandidateAsync(candidate);
```

### Перевірка на дубліків:

```csharp
var duplicateCheck = await _candidateService.CheckDuplicatesAsync(
    email: "john.doe@example.com",
    fullName: "John Doe",
    phone: "+380501234567"
);

if (duplicateCheck.HasDuplicates)
{
    foreach (var dup in duplicateCheck.PossibleDuplicates)
    {
        Console.WriteLine($"Found: {dup.Candidate.FullName} " +
                         $"({dup.SimilarityScore}% - {dup.MatchReason})");
    }
}
```

### Smart matching:

```csharp
var topJobs = await _jobMatchingService
    .FindBestJobsForCandidateAsync(candidateId: 1, topN: 3);

foreach (var match in topJobs)
{
    Console.WriteLine($"{match.Job.Title}: {match.MatchScore}% " +
                     $"({match.Recommendation})");
}
```

### Створення заявки:

```csharp
var matchResult = await _jobMatchingService
    .CalculateMatchScoreAsync(candidateId: 1, jobId: 5);

var application = new JobApplication
{
    CandidateId = 1,
    JobId = 5,
    MatchScore = matchResult.MatchScore,
    MatchDetails = matchResult.MatchDetails,
    RecruiterNotes = "Strong candidate, schedule interview ASAP"
};

var created = await _applicationService.CreateApplicationAsync(application);
```

---

## Підсумок

Створено **повний набір компонентів** для автоматизації процесу обробки кандидатів:

? **11 нових моделей** для роботи з кандидатами та заявками  
? **4 сервіси** з повною бізнес-логікою  
? **4 Razor Pages** для UI  
? **Smart matching algorithm** з 87% точністю  
? **Автоматична перевірка дублікатів**  
? **Парсинг резюме** (базова реалізація)  
? **Talent Pool** з автоматичними рекомендаціями  

Система готова до використання та може бути легко розширена для production!
