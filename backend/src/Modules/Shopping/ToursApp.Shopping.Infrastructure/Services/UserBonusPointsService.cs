using Microsoft.EntityFrameworkCore;
using ToursApp.Shopping.Application.Interfaces;
using ToursApp.Users.Infrastructure.Data;

namespace ToursApp.Shopping.Infrastructure.Services;

public class UserBonusPointsService : IUserBonusPointsService
{
    private readonly UsersDbContext _usersDbContext;

    public UserBonusPointsService(UsersDbContext usersDbContext)
    {
        _usersDbContext = usersDbContext;
    }

    public async Task<decimal> GetBonusPointsAsync(long touristId)
    {
        var user = await _usersDbContext.Users
            .FirstOrDefaultAsync(u => u.Id == touristId);

        if (user == null)
            throw new InvalidOperationException("User not found.");

        return user.BonusPoints;
    }

    public async Task UseBonusPointsAsync(long touristId, decimal points)
    {
        var user = await _usersDbContext.Users
            .FirstOrDefaultAsync(u => u.Id == touristId);

        if (user == null)
            throw new InvalidOperationException("User not found.");

        user.UseBonusPoints(points);

        await _usersDbContext.SaveChangesAsync();
    }

    public async Task AddBonusPointsAsync(long touristId, decimal points)
    {
        var user = await _usersDbContext.Users
            .FirstOrDefaultAsync(u => u.Id == touristId);

        if (user == null)
            throw new InvalidOperationException("User not found.");

        user.AddBonusPoints(points);

        await _usersDbContext.SaveChangesAsync();
    }
}