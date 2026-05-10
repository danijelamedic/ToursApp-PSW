using Moq;
using ToursApp.Shopping.Application.Features.AddTourToCart;
using ToursApp.Shopping.Application.Interfaces;
using Xunit;

namespace ToursApp.Shopping.Tests.Features;

public class AddTourToCartHandlerTests
{
    [Fact]
    public async Task Adds_tour_to_cart_when_tour_is_published()
    {
        // Arrange
        var cartRepository = new Mock<ICartRepository>();
        var tourCatalog = new Mock<ITourCatalog>();

        tourCatalog
            .Setup(x => x.IsPublishedAsync(10))
            .ReturnsAsync(true);

        cartRepository
            .Setup(x => x.ExistsAsync(1, 10))
            .ReturnsAsync(false);

        var handler = new AddTourToCartHandler(
            cartRepository.Object,
            tourCatalog.Object);

        var command = new AddTourToCartCommand(1, 10);

        // Act
        await handler.Handle(command);

        // Assert
        cartRepository.Verify(
            x => x.AddAsync(It.IsAny<Core.Domain.Cart.CartItem>()),
            Times.Once);
    }

    [Fact]
    public async Task Throws_when_tour_is_not_published()
    {
        // Arrange
        var cartRepository = new Mock<ICartRepository>();
        var tourCatalog = new Mock<ITourCatalog>();

        tourCatalog
            .Setup(x => x.IsPublishedAsync(10))
            .ReturnsAsync(false);

        var handler = new AddTourToCartHandler(
            cartRepository.Object,
            tourCatalog.Object);

        var command = new AddTourToCartCommand(1, 10);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.Handle(command));

        cartRepository.Verify(
            x => x.AddAsync(It.IsAny<Core.Domain.Cart.CartItem>()),
            Times.Never);
    }

    [Fact]
    public async Task Throws_when_tour_is_already_in_cart()
    {
        // Arrange
        var cartRepository = new Mock<ICartRepository>();
        var tourCatalog = new Mock<ITourCatalog>();

        tourCatalog
            .Setup(x => x.IsPublishedAsync(10))
            .ReturnsAsync(true);

        cartRepository
            .Setup(x => x.ExistsAsync(1, 10))
            .ReturnsAsync(true);

        var handler = new AddTourToCartHandler(
            cartRepository.Object,
            tourCatalog.Object);

        var command = new AddTourToCartCommand(1, 10);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.Handle(command));

        cartRepository.Verify(
            x => x.AddAsync(It.IsAny<Core.Domain.Cart.CartItem>()),
            Times.Never);
    }
}