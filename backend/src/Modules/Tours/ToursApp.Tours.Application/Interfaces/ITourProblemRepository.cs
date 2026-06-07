using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Application.Interfaces;

public interface ITourProblemRepository
{
    Task AddAsync(TourProblem problem);
    Task<TourProblem?> GetByIdAsync(long id);
    Task SaveChangesAsync();
    Task<List<TourProblem>> GetByGuideIdAsync(long guideId);
    Task<List<TourProblem>> GetInReviewAsync();
    Task<List<TourProblem>> GetByTouristIdAsync(long touristId);
}