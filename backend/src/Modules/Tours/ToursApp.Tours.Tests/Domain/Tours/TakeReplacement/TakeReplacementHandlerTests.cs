using Moq;
using ToursApp.Tours.Application.Features.Tours.TakeReplacement;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.TakeReplacement;

public class TakeReplacementHandlerTests
{
    private readonly Mock<ITourRepository> _tourRepositoryMock;
    private readonly TakeReplacementHandler _handler;

    public TakeReplacementHandlerTests()
    {
        _tourRepositoryMock = new Mock<ITourRepository>();
        _handler = new TakeReplacementHandler(_tourRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_Should_Take_Replacement_When_Guide_Is_Available()
    {
        var tour = CreateReplacementRequestedTour();

        _tourRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(tour);

        _tourRepositoryMock
            .Setup(repository => repository.GetByGuideIdAsync(2))
            .ReturnsAsync(new List<Tour>());

        var command = new TakeReplacementCommand(1, 2);

        var result = await _handler.Handle(command);

        Assert.True(result.Success);
        Assert.Equal(2, tour.GuideId);
        Assert.Equal(TourStatus.Published, tour.Status);

        _tourRepositoryMock.Verify(
            repository => repository.UpdateAsync(tour),
            Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Guide_Already_Has_Tour_On_Same_Date()
    {
        var tour = CreateReplacementRequestedTour();
        var guideTourOnSameDate = CreatePublishedTour(tour.Date, 2);

        _tourRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(tour);

        _tourRepositoryMock
            .Setup(repository => repository.GetByGuideIdAsync(2))
            .ReturnsAsync(new List<Tour> { guideTourOnSameDate });

        var command = new TakeReplacementCommand(1, 2);

        var result = await _handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Guide already has a tour on this date.", result.ErrorMessage);

        _tourRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Tour>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Tour_Does_Not_Exist()
    {
        _tourRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync((Tour?)null);

        var command = new TakeReplacementCommand(1, 2);

        var result = await _handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Tour not found.", result.ErrorMessage);

        _tourRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Tour>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Original_Guide_Tries_To_Take_Replacement()
    {
        var tour = CreateReplacementRequestedTour();

        _tourRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(tour);

        var command = new TakeReplacementCommand(1, 1);

        var result = await _handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Original guide cannot take replacement.", result.ErrorMessage);

        _tourRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Tour>()),
            Times.Never);
    }

    private static Tour CreateReplacementRequestedTour()
    {
        var tour = CreatePublishedTour(DateTime.UtcNow.AddDays(5), 1);

        tour.RequestReplacement(1);

        return tour;
    }

    private static Tour CreatePublishedTour(DateTime date, long guideId)
    {
        var tour = new Tour(
            "Test Tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Art,
            1000,
            date,
            guideId);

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

        return tour;
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Tour_Is_Not_Requesting_Replacement()
    {
        var tour = CreatePublishedTour(
            DateTime.UtcNow.AddDays(5),
            1);

        _tourRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(tour);

        _tourRepositoryMock
            .Setup(repository => repository.GetByGuideIdAsync(2))
            .ReturnsAsync(new List<Tour>());

        var command = new TakeReplacementCommand(1, 2);

        var result = await _handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal(
            "Tour is not requesting replacement.",
            result.ErrorMessage);

        _tourRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Tour>()),
            Times.Never);
    }
}