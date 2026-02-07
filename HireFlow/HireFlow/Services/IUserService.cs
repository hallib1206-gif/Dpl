using HireFlow.Models;

namespace HireFlow.Services;

/// <summary>
/// Інтерфейс для роботи з користувачами
/// </summary>
public interface IUserService
{
    Task<User?> GetUserByIdAsync(int userId);
    Task<User?> GetUserByEmailAsync(string email);
    Task<List<User>> GetUsersByRoleAsync(UserRole role);
    Task<List<User>> GetAllHiringManagersAsync();
    Task<List<User>> GetAllRecruitersAsync();
}
