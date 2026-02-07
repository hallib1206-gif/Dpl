using HireFlow.Models;

namespace HireFlow.Services;

/// <summary>
/// Реалізація сервісу для роботи з користувачами (In-Memory для демонстрації)
/// </summary>
public class UserService : IUserService
{
    private readonly List<User> _users = new();

    public UserService()
    {
        InitializeSampleUsers();
    }

    public Task<User?> GetUserByIdAsync(int userId)
    {
        return Task.FromResult(_users.FirstOrDefault(u => u.Id == userId));
    }

    public Task<User?> GetUserByEmailAsync(string email)
    {
        return Task.FromResult(_users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)));
    }

    public Task<List<User>> GetUsersByRoleAsync(UserRole role)
    {
        return Task.FromResult(_users.Where(u => u.Role == role && u.IsActive).ToList());
    }

    public Task<List<User>> GetAllHiringManagersAsync()
    {
        return GetUsersByRoleAsync(UserRole.HiringManager);
    }

    public Task<List<User>> GetAllRecruitersAsync()
    {
        return GetUsersByRoleAsync(UserRole.Recruiter);
    }

    private void InitializeSampleUsers()
    {
        _users.Add(new User 
        { 
            Id = 1, 
            FirstName = "Олена", 
            LastName = "Іваненко", 
            Email = "olena.ivanenko@hireflow.com",
            Role = UserRole.Recruiter,
            Department = "HR",
            CreatedAt = DateTime.UtcNow.AddMonths(-6)
        });
        
        _users.Add(new User 
        { 
            Id = 2, 
            FirstName = "Андрій", 
            LastName = "Петренко", 
            Email = "andriy.petrenko@hireflow.com",
            Role = UserRole.HiringManager,
            Department = "Engineering",
            CreatedAt = DateTime.UtcNow.AddMonths(-12)
        });
        
        _users.Add(new User 
        { 
            Id = 3, 
            FirstName = "Марія", 
            LastName = "Коваленко", 
            Email = "maria.kovalenko@hireflow.com",
            Role = UserRole.Recruiter,
            Department = "HR",
            CreatedAt = DateTime.UtcNow.AddMonths(-3)
        });
        
        _users.Add(new User 
        { 
            Id = 4, 
            FirstName = "Дмитро", 
            LastName = "Шевченко", 
            Email = "dmytro.shevchenko@hireflow.com",
            Role = UserRole.HiringManager,
            Department = "Product",
            CreatedAt = DateTime.UtcNow.AddMonths(-8)
        });
        
        _users.Add(new User 
        { 
            Id = 5, 
            FirstName = "Ірина", 
            LastName = "Бондаренко", 
            Email = "iryna.bondarenko@hireflow.com",
            Role = UserRole.HiringManager,
            Department = "Marketing",
            CreatedAt = DateTime.UtcNow.AddMonths(-4)
        });
    }
}
