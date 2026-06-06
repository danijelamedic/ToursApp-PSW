using Microsoft.EntityFrameworkCore;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;
using ToursApp.Tours.Infrastructure.Data;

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

    public async Task<List<Tour>> GetPublishedAsync()
    {
        return await _dbContext.Tours
            .Include(t => t.KeyPoints)
            .Where(t =>
                t.Status == TourStatus.Published &&
                t.Date > DateTime.UtcNow
            )
            .OrderBy(t => t.Date)
            .ToListAsync();
    }

    public async Task<List<Tour>> GetReplacementRequestedAsync()
    {
        return await _dbContext.Tours
            .Where(tour => tour.Status == TourStatus.ReplacementRequested)
            .OrderBy(tour => tour.Date)
            .ToListAsync();
    }

    public async Task<bool> IsGuideOwnerOfTourAsync(long guideId, long tourId)
    {
        return await _dbContext.Tours
            .AnyAsync(t => t.Id == tourId && t.GuideId == guideId);
    }

    public async Task<List<Tour>> GetByIdsAsync(List<long> ids)
    {
        return await _dbContext.Tours
            .Where(t => ids.Contains(t.Id))
            .ToListAsync();
    }
}