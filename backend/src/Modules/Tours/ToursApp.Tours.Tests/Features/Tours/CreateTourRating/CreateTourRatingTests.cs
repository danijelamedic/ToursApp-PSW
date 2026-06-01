using Moq;
using ToursApp.Tours.Application.Features.Tours.CreateTourRating;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Application.Tours.CreateTourRating;
using ToursApp.Tours.Application.Tours.Repositories;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.CreateTourRating;

public class CreateTourRatingTests
{
    [Fact]
    public async Task Handle_Should_Create_Rating_When_Data_Is_Valid()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();
        var ratingRepositoryMock = new Mock<ITourRatingRepository>();
        var purchaseCheckerMock = new Mock<IPurchaseChecker>();

        var tour = new Tour(
            "Finished tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Nature,
            1000,
            DateTime.UtcNow.AddDays(-1),
            2);

        tourRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(tour);

        purchaseCheckerMock
            .Setup(x => x.HasPurchasedTourAsync(5, 1))
            .ReturnsAsync(true);

        ratingRepositoryMock
            .Setup(x => x.ExistsAsync(1, 5))
            .ReturnsAsync(false);

        ratingRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<TourRating>()))
            .Returns(Task.CompletedTask);

        var command = new CreateTourRatingCommand(
            TourId: 1,
            TouristId: 5,
            Rating: 5,
            Comment: "Great tour!");

        var handler = new CreateTourRatingHandler(
            ratingRepositoryMock.Object,
            tourRepositoryMock.Object,
            purchaseCheckerMock.Object);

        var result = await handler.Handle(command);

        Assert.True(result.Success);
        Assert.Null(result.Error);

        ratingRepositoryMock.Verify(
            x => x.AddAsync(It.Is<TourRating>(r =>
                r.TourId == 1 &&
                r.TouristId == 5 &&
                r.Rating == 5 &&
                r.Comment == "Great tour!")),
            Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Tour_Was_Not_Purchased()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();
        var ratingRepositoryMock = new Mock<ITourRatingRepository>();
        var purchaseCheckerMock = new Mock<IPurchaseChecker>();

        var tour = new Tour(
            "Finished tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Nature,
            1000,
            DateTime.UtcNow.AddDays(-1),
            2);

        tourRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(tour);

        purchaseCheckerMock
            .Setup(x => x.HasPurchasedTourAsync(5, 1))
            .ReturnsAsync(false);

        var command = new CreateTourRatingCommand(
            TourId: 1,
            TouristId: 5,
            Rating: 5,
            Comment: "Great tour!");

        var handler = new CreateTourRatingHandler(
            ratingRepositoryMock.Object,
            tourRepositoryMock.Object,
            purchaseCheckerMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Tour was not purchased.", result.Error);

        ratingRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<TourRating>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Tour_Has_Not_Finished_Yet()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();
        var ratingRepositoryMock = new Mock<ITourRatingRepository>();
        var purchaseCheckerMock = new Mock<IPurchaseChecker>();

        var tour = new Tour(
            "Future tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Nature,
            1000,
            DateTime.UtcNow.AddDays(2),
            2);

        tourRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(tour);

        purchaseCheckerMock
            .Setup(x => x.HasPurchasedTourAsync(5, 1))
            .ReturnsAsync(true);

        var command = new CreateTourRatingCommand(
            TourId: 1,
            TouristId: 5,
            Rating: 5,
            Comment: "Great tour!");

        var handler = new CreateTourRatingHandler(
            ratingRepositoryMock.Object,
            tourRepositoryMock.Object,
            purchaseCheckerMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Tour has not finished yet.", result.Error);

        ratingRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<TourRating>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Tour_Is_Already_Rated()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();
        var ratingRepositoryMock = new Mock<ITourRatingRepository>();
        var purchaseCheckerMock = new Mock<IPurchaseChecker>();

        var tour = new Tour(
            "Finished tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Nature,
            1000,
            DateTime.UtcNow.AddDays(-1),
            2);

        tourRepositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(tour);
        purchaseCheckerMock.Setup(x => x.HasPurchasedTourAsync(5, 1)).ReturnsAsync(true);
        ratingRepositoryMock.Setup(x => x.ExistsAsync(1, 5)).ReturnsAsync(true);

        var command = new CreateTourRatingCommand(1, 5, 5, "Great tour!");

        var handler = new CreateTourRatingHandler(
            ratingRepositoryMock.Object,
            tourRepositoryMock.Object,
            purchaseCheckerMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Tour already rated.", result.Error);

        ratingRepositoryMock.Verify(x => x.AddAsync(It.IsAny<TourRating>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Rating_Period_Expired()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();
        var ratingRepositoryMock = new Mock<ITourRatingRepository>();
        var purchaseCheckerMock = new Mock<IPurchaseChecker>();

        var tour = new Tour(
            "Old tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Nature,
            1000,
            DateTime.UtcNow.AddDays(-8),
            2);

        tourRepositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(tour);
        purchaseCheckerMock.Setup(x => x.HasPurchasedTourAsync(5, 1)).ReturnsAsync(true);

        var command = new CreateTourRatingCommand(1, 5, 5, "Great tour!");

        var handler = new CreateTourRatingHandler(
            ratingRepositoryMock.Object,
            tourRepositoryMock.Object,
            purchaseCheckerMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Rating period expired.", result.Error);

        ratingRepositoryMock.Verify(x => x.AddAsync(It.IsAny<TourRating>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Rating_Is_One_Or_Two_And_Comment_Is_Empty()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();
        var ratingRepositoryMock = new Mock<ITourRatingRepository>();
        var purchaseCheckerMock = new Mock<IPurchaseChecker>();

        var tour = new Tour(
            "Finished tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Nature,
            1000,
            DateTime.UtcNow.AddDays(-1),
            2);

        tourRepositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(tour);
        purchaseCheckerMock.Setup(x => x.HasPurchasedTourAsync(5, 1)).ReturnsAsync(true);
        ratingRepositoryMock.Setup(x => x.ExistsAsync(1, 5)).ReturnsAsync(false);

        var command = new CreateTourRatingCommand(1, 5, 1, "");

        var handler = new CreateTourRatingHandler(
            ratingRepositoryMock.Object,
            tourRepositoryMock.Object,
            purchaseCheckerMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Comment is required for ratings 1 and 2.", result.Error);

        ratingRepositoryMock.Verify(x => x.AddAsync(It.IsAny<TourRating>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Rating_Is_Out_Of_Range()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();
        var ratingRepositoryMock = new Mock<ITourRatingRepository>();
        var purchaseCheckerMock = new Mock<IPurchaseChecker>();

        var tour = new Tour(
            "Finished tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Nature,
            1000,
            DateTime.UtcNow.AddDays(-1),
            2);

        tourRepositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(tour);
        purchaseCheckerMock.Setup(x => x.HasPurchasedTourAsync(5, 1)).ReturnsAsync(true);
        ratingRepositoryMock.Setup(x => x.ExistsAsync(1, 5)).ReturnsAsync(false);

        var command = new CreateTourRatingCommand(1, 5, 6, "Invalid rating");

        var handler = new CreateTourRatingHandler(
            ratingRepositoryMock.Object,
            tourRepositoryMock.Object,
            purchaseCheckerMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Rating must be between 1 and 5.", result.Error);

        ratingRepositoryMock.Verify(x => x.AddAsync(It.IsAny<TourRating>()), Times.Never);
    }
}