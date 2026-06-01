using Moq;
using ToursApp.Tours.Application.Features.Tours.RequestReplacement;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.RequestReplacement;

public class RequestReplacementHandlerTests
{
    private readonly Mock<ITourRepository> _tourRepositoryMock;
    private readonly RequestReplacementHandler _handler;

    public RequestReplacementHandlerTests()
    {
        _tourRepositoryMock = new Mock<ITourRepository>();
        _handler = new RequestReplacementHandler(_tourRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_Should_Request_Replacement_When_Tour_Belongs_To_Guide()
    {
        var tour = CreatePublishedTour();

        _tourRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(tour);

        var command = new RequestReplacementCommand(1, 1);

        var result = await _handler.Handle(command);

        Assert.True(result.Success);
        Assert.Equal(TourStatus.ReplacementRequested, tour.Status);

        _tourRepositoryMock.Verify(
            repository => repository.UpdateAsync(tour),
            Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Tour_Does_Not_Exist()
    {
        _tourRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync((Tour?)null);

        var command = new RequestReplacementCommand(1, 1);

        var result = await _handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Tour not found.", result.ErrorMessage);

        _tourRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Tour>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Tour_Does_Not_Belong_To_Guide()
    {
        var tour = CreatePublishedTour();

        _tourRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(tour);

        var command = new RequestReplacementCommand(1, 999);

        var result = await _handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Tour does not belong to guide.", result.ErrorMessage);

        _tourRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Tour>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Tour_Is_Not_Published()
    {
        var tour = new Tour(
            "Draft tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Art,
            1000,
            DateTime.UtcNow.AddDays(5),
            1);

        _tourRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(tour);

        var command = new RequestReplacementCommand(1, 1);

        var result = await _handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal(
            "Only published tours can request replacement.",
            result.ErrorMessage);

        _tourRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Tour>()),
            Times.Never);
    }

    private static Tour CreatePublishedTour()
    {
        var tour = new Tour(
            "Novi Sad walking tour",
            "Tour through the city center.",
            TourDifficulty.Easy,
            TourCategory.Art,
            2500,
            DateTime.UtcNow.AddDays(10),
            1);

        tour.AddKeyPoint(new KeyPoint(
            "Start point",
            "First key point",
            "image1.jpg",
            45.2671,
            19.8335,
            1));

        tour.AddKeyPoint(new KeyPoint(
            "End point",
            "Second key point",
            "image2.jpg",
            45.2680,
            19.8340,
            1));

        tour.Publish();

        return tour;
    }
}