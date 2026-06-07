using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Application.Interfaces;

public interface ITourRepository
{
    Task AddAsync(Tour tour);
    Task<Tour?> GetByIdAsync(long id);
    Task AddKeyPointAsync(KeyPoint keyPoint);
    Task UpdateAsync(Tour tour);
    Task<List<KeyPoint>> GetKeyPointsByTourIdAsync(long tourId);
    Task<List<Tour>> GetByGuideIdAsync(long guideId);
    Task<List<Tour>> GetPublishedAsync();
    Task<List<Tour>> GetReplacementRequestedAsync();
    Task<bool> IsGuideOwnerOfTourAsync(long guideId, long tourId);
    Task<List<Tour>> GetByIdsAsync(List<long> ids);
}