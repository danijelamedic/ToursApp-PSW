using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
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
}