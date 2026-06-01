using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Application.Tours.Repositories;

public interface ITourRatingRepository
{
    Task AddAsync(TourRating rating);
    Task<bool> ExistsAsync(long tourId, long touristId);
}