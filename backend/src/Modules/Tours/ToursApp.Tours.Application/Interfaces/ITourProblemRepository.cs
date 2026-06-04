using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Application.Interfaces;

public interface ITourProblemRepository
{
    Task AddAsync(TourProblem problem);
}