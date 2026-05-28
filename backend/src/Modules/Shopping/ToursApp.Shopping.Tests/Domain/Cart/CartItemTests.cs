using ToursApp.Shopping.Core.Domain.Cart;
using Xunit;

namespace ToursApp.Shopping.Tests.Domain.Cart;

public class CartItemTests
{
    [Fact]
    public void Creates_cart_item()
    {
        // Arrange
        long touristId = 1;
        long tourId = 10;

        // Act
        var cartItem = new CartItem(touristId, tourId);

        // Assert
        Assert.Equal(touristId, cartItem.TouristId);
        Assert.Equal(tourId, cartItem.TourId);
    }
}