using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ToursApp.Tours.Infrastructure.Repositories;

public class TourRepository : ITourRepository
{
    private readonly ToursDbContext _dbContext;

    public TourRepository(ToursDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Tour tour)
    {
        await _dbContext.Tours.AddAsync(tour);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<Tour?> GetByIdAsync(long id)
    {
        return await _dbContext.Tours
            .Include(t => t.KeyPoints)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task AddKeyPointAsync(KeyPoint keyPoint)
    {
        await _dbContext.KeyPoints.AddAsync(keyPoint);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Tour tour)
    {
        _dbContext.Tours.Update(tour);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<List<KeyPoint>> GetKeyPointsByTourIdAsync(long tourId)
    {
        return await _dbContext.KeyPoints
            .Where(kp => kp.TourId == tourId)
            .OrderBy(kp => kp.Id)
            .ToListAsync();
    }

    public async Task<List<Tour>> GetByGuideIdAsync(long guideId)
    {
        return await _dbContext.Tours
            .Include(t => t.KeyPoints)
            .Where(t => t.GuideId == guideId)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }
}