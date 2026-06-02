using Moq;
using ToursApp.BuildingBlocks.Core.Emails;
using ToursApp.Shopping.Application.Interfaces;
using ToursApp.Tours.Application.Features.Tours.CancelReplacementTours;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.CancelReplacementTours;

public class CancelReplacementToursHandlerTests
{
    [Fact]
    public async Task Handle_Should_Cancel_Replacement_Requested_Tours_When_Less_Than_24_Hours_Remain()
    {
        var repositoryMock = new Mock<ITourRepository>();

        var tour = CreateReplacementRequestedTour(DateTime.UtcNow.AddHours(23));
        var purchaseRepositoryMock = new Mock<IPurchaseRepository>();
        var bonusPointsServiceMock = new Mock<IUserBonusPointsService>();
        var emailServiceMock = new Mock<IEmailService>();
        var userCatalogMock = new Mock<IUserCatalog>();

        repositoryMock
            .Setup(repository => repository.GetReplacementRequestedAsync())
            .ReturnsAsync(new List<Tour> { tour });

        purchaseRepositoryMock
            .Setup(repository => repository.GetTouristIdsByTourIdAsync(tour.Id))
            .ReturnsAsync(new List<long> { 10, 11 });

        userCatalogMock
            .Setup(catalog => catalog.GetUserInfoAsync(10))
            .ReturnsAsync(new UserInfo
            {
                Id = 10,
                Email = "tourist10@test.com"
            });

        userCatalogMock
            .Setup(catalog => catalog.GetUserInfoAsync(11))
            .ReturnsAsync(new UserInfo
            {
                Id = 11,
                Email = "tourist11@test.com"
            });

        var handler = new CancelReplacementToursHandler(
            repositoryMock.Object,
            purchaseRepositoryMock.Object,
            bonusPointsServiceMock.Object,
            emailServiceMock.Object,
            userCatalogMock.Object);

        var result = await handler.Handle();

        Assert.True(result.Success);
        Assert.Equal(TourStatus.Cancelled, tour.Status);
        Assert.Equal(1, result.CancelledCount);

        repositoryMock.Verify(
            repository => repository.UpdateAsync(tour),
            Times.Once);

        bonusPointsServiceMock.Verify(
            service => service.AddBonusPointsAsync(10, tour.Price),
            Times.Once);

        bonusPointsServiceMock.Verify(
            service => service.AddBonusPointsAsync(11, tour.Price),
            Times.Once);

        emailServiceMock.Verify(
            service => service.SendEmailAsync(
                "tourist10@test.com",
                "Tour cancelled",
                It.Is<string>(body => body.Contains(tour.Name))),
            Times.Once);

        emailServiceMock.Verify(
            service => service.SendEmailAsync(
                "tourist11@test.com",
                "Tour cancelled",
                It.Is<string>(body => body.Contains(tour.Name))),
            Times.Once);
    }

    private static Tour CreateReplacementRequestedTour(DateTime date)
    {
        var tour = new Tour(
            "Test Tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Art,
            1000,
            date,
            1);

        tour.AddKeyPoint(new KeyPoint(
            "KP1",
            "Desc",
            "image1.jpg",
            45,
            19,
            1));

        tour.AddKeyPoint(new KeyPoint(
            "KP2",
            "Desc",
            "image2.jpg",
            45,
            19,
            1));

        tour.Publish();
        tour.RequestReplacement(1);

        return tour;
    }
}