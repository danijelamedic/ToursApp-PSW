using Microsoft.EntityFrameworkCore;
using ToursApp.Tours.Application.Tours.Repositories;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Infrastructure.Data;

namespace ToursApp.Tours.Infrastructure.Repositories;

public class TourRatingRepository : ITourRatingRepository
{
    private readonly ToursDbContext _dbContext;

    public TourRatingRepository(ToursDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(TourRating rating)
    {
        _dbContext.TourRatings.Add(rating);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(long tourId, long touristId)
    {
        return await _dbContext.TourRatings
            .AnyAsync(r => r.TourId == tourId && r.TouristId == touristId);
    }
}