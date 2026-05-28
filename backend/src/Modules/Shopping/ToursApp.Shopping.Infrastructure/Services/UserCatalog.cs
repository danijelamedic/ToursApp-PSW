using Microsoft.EntityFrameworkCore;
using ToursApp.Shopping.Application.Interfaces;
using ToursApp.Users.Infrastructure.Data;

namespace ToursApp.Shopping.Infrastructure.Services;

public class UserCatalog : IUserCatalog
{
    private readonly UsersDbContext _usersDbContext;

    public UserCatalog(UsersDbContext usersDbContext)
    {
        _usersDbContext = usersDbContext;
    }

    public async Task<UserInfo?> GetUserInfoAsync(long userId)
    {
        return await _usersDbContext.Users
            .Where(u => u.Id == userId)
            .Select(u => new UserInfo
            {
                Id = u.Id,
                Email = u.Email,
                FullName = u.FirstName + " " + u.LastName,
                BonusPoints = u.BonusPoints
            })
            .FirstOrDefaultAsync();
    }
}