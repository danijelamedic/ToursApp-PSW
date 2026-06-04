using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Infrastructure.Data;

namespace ToursApp.Tours.Infrastructure.Repositories;

public class TourProblemRepository : ITourProblemRepository
{
    private readonly ToursDbContext _context;

    public TourProblemRepository(ToursDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(TourProblem problem)
    {
        await _context.TourProblems.AddAsync(problem);
        await _context.SaveChangesAsync();
    }
}