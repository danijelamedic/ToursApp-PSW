using Microsoft.EntityFrameworkCore;
using ToursApp.Shopping.Application.Interfaces;
using ToursApp.Shopping.Core.Domain.Purchase;
using ToursApp.Shopping.Infrastructure.Data;

namespace ToursApp.Shopping.Infrastructure.Repositories;

public class PurchaseRepository : IPurchaseRepository
{
    private readonly ShoppingDbContext _context;

    public PurchaseRepository(ShoppingDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Purchase purchase)
    {
        await _context.Purchases.AddAsync(purchase);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyCollection<Purchase>> GetByTouristIdAsync(long touristId)
    {
        return await _context.Purchases
            .Include(p => p.Items)
            .Where(p => p.TouristId == touristId)
            .OrderByDescending(p => p.PurchasedAt)
            .ToListAsync();
    }

    public async Task<List<Purchase>> GetPurchasesWithoutReminderAsync()
    {
        return await _context.Purchases
            .Include(p => p.Items)
            .Where(p => !p.ReminderSent)
            .ToListAsync();
    }

    public async Task UpdateAsync(Purchase purchase)
    {
        _context.Purchases.Update(purchase);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(long touristId, long tourId)
    {
        return await _context.Purchases
            .Include(p => p.Items)
            .AnyAsync(p =>
                p.TouristId == touristId &&
                p.Items.Any(i => i.TourId == tourId));
    }

    public async Task<List<long>> GetTouristIdsByTourIdAsync(long tourId)
    {
        return await _context.Purchases
            .Include(p => p.Items)
            .Where(p => p.Items.Any(i => i.TourId == tourId))
            .Select(p => p.TouristId)
            .Distinct()
            .ToListAsync();
    }
}