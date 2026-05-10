using Moq;
using ToursApp.Tours.Application.Features.Tours.GetPublishedTourDetails;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.GetPublishedTourDetails;

public class GetPublishedTourDetailsHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_Published_Future_Tour_Details()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();

        var tour = new Tour(
            "Novi Sad walking tour",
            "Tour through the city center.",
            TourDifficulty.Easy,
            TourCategory.Art,
            2500,
            DateTime.UtcNow.AddDays(10),
            2);

        tour.AddKeyPoint(new KeyPoint(
            "Petrovaradin fortress",
            "Famous fortress in Novi Sad.",
            "/images/fortress.jpg",
            45.252,
            19.862,
            1));

        tour.AddKeyPoint(new KeyPoint(
            "City center",
            "Main city square.",
            "/images/center.jpg",
            45.255,
            19.845,
            1));

        tour.Publish();

        tourRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(tour);

        var handler = new GetPublishedTourDetailsHandler(tourRepositoryMock.Object);

        var result = await handler.Handle(1);

        Assert.True(result.Success);
        Assert.Null(result.Error);
        Assert.NotNull(result.Tour);
        Assert.Equal("Novi Sad walking tour", result.Tour.Name);
        Assert.Equal("Published", result.Tour.Status);
        Assert.Equal(2, result.Tour.KeyPoints.Count);

        tourRepositoryMock.Verify(x => x.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Tour_Is_Draft()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();

        var draftTour = new Tour(
            "Draft tour",
            "Draft description",
            TourDifficulty.Easy,
            TourCategory.Nature,
            1000,
            DateTime.UtcNow.AddDays(10),
            2);

        tourRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(draftTour);

        var handler = new GetPublishedTourDetailsHandler(tourRepositoryMock.Object);

        var result = await handler.Handle(1);

        Assert.False(result.Success);
        Assert.Equal("Tour is not available.", result.Error);
        Assert.Null(result.Tour);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Tour_Is_In_Past()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();

        var pastTour = new Tour(
            "Past tour",
            "Past description",
            TourDifficulty.Easy,
            TourCategory.Art,
            1000,
            DateTime.UtcNow.AddDays(-1),
            2);

        pastTour.AddKeyPoint(new KeyPoint(
            "Point 1",
            "Description 1",
            "/images/point1.jpg",
            45.252,
            19.862,
            1));

        pastTour.AddKeyPoint(new KeyPoint(
            "Point 2",
            "Description 2",
            "/images/point2.jpg",
            45.255,
            19.845,
            1));

        pastTour.Publish();

        tourRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(pastTour);

        var handler = new GetPublishedTourDetailsHandler(tourRepositoryMock.Object);

        var result = await handler.Handle(1);

        Assert.False(result.Success);
        Assert.Equal("Tour is not available.", result.Error);
        Assert.Null(result.Tour);
    }
}