using Moq;
using ToursApp.BuildingBlocks.Core.Emails;
using ToursApp.Shopping.Application.Features.Purchase.ConfirmPurchase;
using ToursApp.Shopping.Application.Interfaces;
using ToursApp.Shopping.Core.Domain.Cart;
using Xunit;

namespace ToursApp.Shopping.Tests.Features.Purchase;

public class ConfirmPurchaseHandlerTests
{
    [Fact]
    public async Task Throws_when_cart_is_empty()
    {
        // Arrange
        var cartRepository = new Mock<ICartRepository>();
        var purchaseRepository = new Mock<IPurchaseRepository>();
        var userBonusPointsService = new Mock<IUserBonusPointsService>();
        var tourCatalog = new Mock<ITourCatalog>();
        var emailService = new Mock<IEmailService>();
        var userCatalog = new Mock<IUserCatalog>();

        cartRepository
            .Setup(x => x.GetByTouristIdAsync(1))
            .ReturnsAsync(new List<Core.Domain.Cart.CartItem>());

        userCatalog
           .Setup(x => x.GetUserInfoAsync(1))
           .ReturnsAsync(new UserInfo
           {
               Id = 1,
               Email = "tourist@test.com",
               FullName = "Test Tourist"
           });

        var handler = new ConfirmPurchaseHandler(
            cartRepository.Object,
            purchaseRepository.Object,
            userBonusPointsService.Object,
            tourCatalog.Object,
            emailService.Object,
            userCatalog.Object);

        var command = new ConfirmPurchaseCommand
        {
            TouristId = 1,
            UseBonusPoints = false
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(command));

        purchaseRepository.Verify(
            x => x.AddAsync(It.IsAny<Core.Domain.Purchase.Purchase>()),
            Times.Never);
    }

    [Fact]
    public async Task Confirms_purchase_without_bonus_points()
    {
        // Arrange
        var cartRepository = new Mock<ICartRepository>();
        var purchaseRepository = new Mock<IPurchaseRepository>();
        var userBonusPointsService = new Mock<IUserBonusPointsService>();
        var tourCatalog = new Mock<ITourCatalog>();
        var emailService = new Mock<IEmailService>();
        var userCatalog = new Mock<IUserCatalog>();

        var cartItems = new List<Core.Domain.Cart.CartItem>
    {
        new Core.Domain.Cart.CartItem(1, 10),
        new Core.Domain.Cart.CartItem(1, 11)
    };

        var tourInfos = new List<CartTourInfo>
    {
        new CartTourInfo(10, "City tour", 100, DateTime.Now),
        new CartTourInfo(11, "Museum tour", 50, DateTime.Now)
    };

        cartRepository
            .Setup(x => x.GetByTouristIdAsync(1))
            .ReturnsAsync(cartItems);

        tourCatalog
            .Setup(x => x.GetTourInfoAsync(It.IsAny<IEnumerable<long>>()))
            .ReturnsAsync(tourInfos);

        userCatalog
           .Setup(x => x.GetUserInfoAsync(1))
           .ReturnsAsync(new UserInfo
           {
               Id = 1,
               Email = "tourist@test.com",
               FullName = "Test Tourist"
           });

        var handler = new ConfirmPurchaseHandler(
            cartRepository.Object,
            purchaseRepository.Object,
            userBonusPointsService.Object,
            tourCatalog.Object,
            emailService.Object,
            userCatalog.Object);

        var command = new ConfirmPurchaseCommand
        {
            TouristId = 1,
            UseBonusPoints = false
        };

        // Act
        var response = await handler.HandleAsync(command);

        // Assert
        Assert.Equal(150, response.OriginalPrice);
        Assert.Equal(0, response.UsedBonusPoints);
        Assert.Equal(150, response.FinalPrice);

        purchaseRepository.Verify(
            x => x.AddAsync(It.IsAny<Core.Domain.Purchase.Purchase>()),
            Times.Once);
    }

    [Fact]
    public async Task Confirms_purchase_with_bonus_points()
    {
        // Arrange
        var cartRepository = new Mock<ICartRepository>();
        var purchaseRepository = new Mock<IPurchaseRepository>();
        var userBonusPointsService = new Mock<IUserBonusPointsService>();
        var tourCatalog = new Mock<ITourCatalog>();
        var emailService = new Mock<IEmailService>(); 
        var userCatalog = new Mock<IUserCatalog>();

        var cartItems = new List<Core.Domain.Cart.CartItem>
    {
        new Core.Domain.Cart.CartItem(1, 10)
    };

        var tourInfos = new List<CartTourInfo>
    {
        new CartTourInfo(10, "City tour", 100, DateTime.Now)
    };

        cartRepository
            .Setup(x => x.GetByTouristIdAsync(1))
            .ReturnsAsync(cartItems);

        tourCatalog
            .Setup(x => x.GetTourInfoAsync(It.IsAny<IEnumerable<long>>()))
            .ReturnsAsync(tourInfos);

        userCatalog
           .Setup(x => x.GetUserInfoAsync(1))
           .ReturnsAsync(new UserInfo
           {
               Id = 1,
               Email = "tourist@test.com",
               FullName = "Test Tourist"
           });

        userBonusPointsService
            .Setup(x => x.GetBonusPointsAsync(1))
            .ReturnsAsync(30);

        var handler = new ConfirmPurchaseHandler(
            cartRepository.Object,
            purchaseRepository.Object,
            userBonusPointsService.Object,
            tourCatalog.Object,
            emailService.Object,
            userCatalog.Object);

        var command = new ConfirmPurchaseCommand
        {
            TouristId = 1,
            UseBonusPoints = true
        };

        // Act
        var response = await handler.HandleAsync(command);

        // Assert
        Assert.Equal(100, response.OriginalPrice);
        Assert.Equal(30, response.UsedBonusPoints);
        Assert.Equal(70, response.FinalPrice);

        purchaseRepository.Verify(
            x => x.AddAsync(It.IsAny<Core.Domain.Purchase.Purchase>()),
            Times.Once);
    }

    [Fact]
    public async Task Uses_only_needed_bonus_points_when_user_has_more_than_price()
    {
        // Arrange
        var cartRepository = new Mock<ICartRepository>();
        var purchaseRepository = new Mock<IPurchaseRepository>();
        var userBonusPointsService = new Mock<IUserBonusPointsService>();
        var tourCatalog = new Mock<ITourCatalog>();
        var emailService = new Mock<IEmailService>();
        var userCatalog = new Mock<IUserCatalog>();

        var cartItems = new List<Core.Domain.Cart.CartItem>
    {
        new Core.Domain.Cart.CartItem(1, 10)
    };

        var tourInfos = new List<CartTourInfo>
    {
        new CartTourInfo(10, "City tour", 100, DateTime.Now)
    };

        cartRepository
            .Setup(x => x.GetByTouristIdAsync(1))
            .ReturnsAsync(cartItems);

        tourCatalog
            .Setup(x => x.GetTourInfoAsync(It.IsAny<IEnumerable<long>>()))
            .ReturnsAsync(tourInfos);

        userCatalog
           .Setup(x => x.GetUserInfoAsync(1))
           .ReturnsAsync(new UserInfo
           {
               Id = 1,
               Email = "tourist@test.com",
               FullName = "Test Tourist"
           });

        userBonusPointsService
            .Setup(x => x.GetBonusPointsAsync(1))
            .ReturnsAsync(500);

        var handler = new ConfirmPurchaseHandler(
            cartRepository.Object,
            purchaseRepository.Object,
            userBonusPointsService.Object,
            tourCatalog.Object,
            emailService.Object,
            userCatalog.Object);

        var command = new ConfirmPurchaseCommand
        {
            TouristId = 1,
            UseBonusPoints = true
        };

        // Act
        var response = await handler.HandleAsync(command);

        // Assert
        Assert.Equal(100, response.OriginalPrice);
        Assert.Equal(100, response.UsedBonusPoints);
        Assert.Equal(0, response.FinalPrice);
    }

    [Fact]
    public async Task Clears_cart_after_purchase_is_confirmed()
    {
        var cartRepository = new Mock<ICartRepository>();
        var purchaseRepository = new Mock<IPurchaseRepository>();
        var userBonusPointsService = new Mock<IUserBonusPointsService>();
        var tourCatalog = new Mock<ITourCatalog>();
        var emailService = new Mock<IEmailService>();
        var userCatalog = new Mock<IUserCatalog>();

        var cartItems = new List<Core.Domain.Cart.CartItem>
    {
        new Core.Domain.Cart.CartItem(1, 10),
        new Core.Domain.Cart.CartItem(1, 11)
    };

        var tourInfos = new List<CartTourInfo>
    {
        new CartTourInfo(10, "City tour", 100, DateTime.Now),
        new CartTourInfo(11, "Museum tour", 50, DateTime.Now)
    };

        cartRepository.Setup(x => x.GetByTouristIdAsync(1)).ReturnsAsync(cartItems);
        tourCatalog.Setup(x => x.GetTourInfoAsync(It.IsAny<IEnumerable<long>>())).ReturnsAsync(tourInfos);

        userCatalog
           .Setup(x => x.GetUserInfoAsync(1))
           .ReturnsAsync(new UserInfo
           {
               Id = 1,
               Email = "tourist@test.com",
               FullName = "Test Tourist"
           });

        var handler = new ConfirmPurchaseHandler(
            cartRepository.Object,
            purchaseRepository.Object,
            userBonusPointsService.Object,
            tourCatalog.Object,
            emailService.Object,
            userCatalog.Object);

        await handler.HandleAsync(new ConfirmPurchaseCommand
        {
            TouristId = 1,
            UseBonusPoints = false
        });

        cartRepository.Verify(x => x.DeleteAsync(cartItems[0]), Times.Once);
        cartRepository.Verify(x => x.DeleteAsync(cartItems[1]), Times.Once);
    }

    [Fact]
    public async Task Confirms_purchase_and_sends_confirmation_email()
    {
        // Arrange
        var cartRepository = new Mock<ICartRepository>();
        var purchaseRepository = new Mock<IPurchaseRepository>();
        var userBonusPointsService = new Mock<IUserBonusPointsService>();
        var tourCatalog = new Mock<ITourCatalog>();
        var emailService = new Mock<IEmailService>();
        var userCatalog = new Mock<IUserCatalog>();

        var cartItems = new List<Core.Domain.Cart.CartItem>
    {
        new Core.Domain.Cart.CartItem(1, 10),
        new Core.Domain.Cart.CartItem(1, 11)
    };

        var tourInfos = new List<CartTourInfo>
    {
        new CartTourInfo(10, "City tour", 100, DateTime.Now),
        new CartTourInfo(11, "Museum tour", 50, DateTime.Now)
    };

        cartRepository
            .Setup(x => x.GetByTouristIdAsync(1))
            .ReturnsAsync(cartItems);

        tourCatalog
            .Setup(x => x.GetTourInfoAsync(It.IsAny<IEnumerable<long>>()))
            .ReturnsAsync(tourInfos);

        userCatalog
            .Setup(x => x.GetUserInfoAsync(1))
            .ReturnsAsync(new UserInfo
            {
                Id = 1,
                Email = "tourist@test.com",
                FullName = "Test Tourist"
            });

        var handler = new ConfirmPurchaseHandler(
            cartRepository.Object,
            purchaseRepository.Object,
            userBonusPointsService.Object,
            tourCatalog.Object,
            emailService.Object,
            userCatalog.Object);

        var command = new ConfirmPurchaseCommand
        {
            TouristId = 1,
            UseBonusPoints = false
        };

        // Act
        var response = await handler.HandleAsync(command);

        // Assert
        Assert.Equal(150, response.OriginalPrice);
        Assert.Equal(0, response.UsedBonusPoints);
        Assert.Equal(150, response.FinalPrice);

        purchaseRepository.Verify(
            x => x.AddAsync(It.IsAny<Core.Domain.Purchase.Purchase>()),
            Times.Once);

        emailService.Verify(
            x => x.SendEmailAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.Is<string>(body =>
                    body.Contains("City tour") &&
                    body.Contains("Museum tour"))),
            Times.Once);

    }
}