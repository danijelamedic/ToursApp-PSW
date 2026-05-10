using Microsoft.EntityFrameworkCore;
using ToursApp.Shopping.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours.Enums;
using ToursApp.Tours.Infrastructure.Data;

namespace ToursApp.Shopping.Infrastructure.Services;

public class TourCatalog : ITourCatalog
{
    private readonly ToursDbContext _toursDbContext;

    public TourCatalog(ToursDbContext toursDbContext)
    {
        _toursDbContext = toursDbContext;
    }

    public async Task<bool> IsPublishedAsync(long tourId)
    {
        return await _toursDbContext.Tours
            .AnyAsync(tour =>
                tour.Id == tourId &&
                tour.Status == TourStatus.Published);
    }
}