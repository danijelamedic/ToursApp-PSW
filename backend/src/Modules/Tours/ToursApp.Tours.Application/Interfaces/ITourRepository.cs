using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Application.Interfaces;

public interface ITourRepository
{
    Task AddAsync(Tour tour);
}