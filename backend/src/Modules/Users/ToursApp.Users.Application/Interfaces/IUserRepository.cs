using ToursApp.Users.Core.Domain.Users;

namespace ToursApp.Users.Application.Interfaces;

public interface IUserRepository
{
    Task<bool> ExistsByUsernameAsync(string username);
    Task<bool> ExistsByEmailAsync(string email);
    Task AddAsync(User user);
    Task<User?> GetByUsernameAsync(string username);
    Task UpdateAsync(User user);
    Task<List<User>> GetBlockedUsersAsync();
    Task<User?> GetByIdAsync(long id);
    Task<List<User>> GetTouristsForRecommendationsAsync();
}
