using HireFlow.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages(options =>
{
    // Задаємо кореневу папку для нових Razor Pages
    options.RootDirectory = "/Pages";
});

// Реєструємо сервіси HireFlow
builder.Services.AddSingleton<IJobService, JobService>();
builder.Services.AddSingleton<IUserService, UserService>();

// Реєструємо сервіси для роботи з кандидатами
builder.Services.AddSingleton<ICandidateService, CandidateService>();
builder.Services.AddSingleton<IResumeParserService, ResumeParserService>();
builder.Services.AddSingleton<IJobApplicationService, JobApplicationService>();
builder.Services.AddSingleton<IJobMatchingService, JobMatchingService>();

// Реєструємо DataSeeder
builder.Services.AddTransient<DataSeeder>();

var app = builder.Build();

// Ініціалізація тестових даних (тільки в Development)
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
        await seeder.SeedAllDataAsync();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
