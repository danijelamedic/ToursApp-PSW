using Microsoft.EntityFrameworkCore;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;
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

    public async Task<TourProblem?> GetByIdAsync(long id)
    {
        return await _context.TourProblems
            .Include(p => p.StatusEvents)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<List<TourProblem>> GetByGuideIdAsync(long guideId)
    {
        return await _context.TourProblems
            .Include(p => p.StatusEvents)
            .Where(p => _context.Tours
                .Any(t => t.Id == p.TourId && t.GuideId == guideId))
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<TourProblem>> GetInReviewAsync()
    {
        return await _context.TourProblems
            .Include(p => p.StatusEvents)
            .Where(p => p.Status == TourProblemStatus.InReview)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<TourProblem>> GetByTouristIdAsync(long touristId)
    {
        return await _context.TourProblems
            .Where(p => p.TouristId == touristId)
            .ToListAsync();
    }
}