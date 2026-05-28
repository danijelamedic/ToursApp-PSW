using Microsoft.EntityFrameworkCore;
using ToursApp.Shopping.Application.Interfaces;
using ToursApp.Shopping.Core.Domain.Cart;
using ToursApp.Shopping.Infrastructure.Data;

namespace ToursApp.Shopping.Infrastructure.Repositories;

public class CartRepository : ICartRepository
{
    private readonly ShoppingDbContext _dbContext;

    public CartRepository(ShoppingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsAsync(long touristId, long tourId)
    {
        return await _dbContext.CartItems
            .AnyAsync(x =>
                x.TouristId == touristId &&
                x.TourId == tourId);
    }

    public async Task AddAsync(CartItem cartItem)
    {
        await _dbContext.CartItems.AddAsync(cartItem);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<IReadOnlyCollection<CartItem>> GetByTouristIdAsync(long touristId)
    {
        return await _dbContext.CartItems
            .Where(x => x.TouristId == touristId)
            .ToListAsync();
    }

    public async Task<CartItem?> GetAsync(long touristId, long tourId)
    {
        return await _dbContext.CartItems
            .FirstOrDefaultAsync(x =>
                x.TouristId == touristId &&
                x.TourId == tourId);
    }

    public async Task DeleteAsync(CartItem cartItem)
    {
        _dbContext.CartItems.Remove(cartItem);

        await _dbContext.SaveChangesAsync();
    }
}