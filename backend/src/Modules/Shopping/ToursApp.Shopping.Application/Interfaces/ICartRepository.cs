using ToursApp.Shopping.Core.Domain.Cart;

namespace ToursApp.Shopping.Application.Interfaces;

public interface ICartRepository
{
    Task<bool> ExistsAsync(long touristId, long tourId);
    Task AddAsync(CartItem cartItem);
    Task<IReadOnlyCollection<CartItem>> GetByTouristIdAsync(long touristId);
    Task<CartItem?> GetAsync(long touristId, long tourId);
    Task DeleteAsync(CartItem cartItem);
}