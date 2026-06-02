using Microsoft.EntityFrameworkCore;
using ToursApp.Users.Application.Interfaces;
using ToursApp.Users.Core.Domain.Users;
using ToursApp.Users.Core.Domain.Users.Enums;
using ToursApp.Users.Infrastructure.Data;

namespace ToursApp.Users.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly UsersDbContext _context;

    public UserRepository(UsersDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByUsernameAsync(string username)
    {
        return await _context.Users.AnyAsync(u => u.Username == username);
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }
    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Username == username);
    }
    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
    public async Task<List<User>> GetBlockedUsersAsync()
    {
        return await _context.Users
            .Where(u => u.IsBlocked)
            .ToListAsync();
    }
    public async Task<User?> GetByIdAsync(long id)
    {
        return await _context.Users
            .Include(u => u.Interests)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<List<User>> GetTouristsForRecommendationsAsync()
    {
        return await _context.Users
            .Include(u => u.Interests)
            .Where(u => u.Role == UserRole.Tourist && u.WantsRecommendations)
            .ToListAsync();
    }
}