using Moq;
using ToursApp.Tours.Application.Features.Tours.AddKeyPoint;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.AddKeyPoint;

public class AddKeyPointHandlerTests
{
    [Fact]
    public async Task Handle_Should_Add_KeyPoint_When_Data_Is_Valid()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();

        var tour = new Tour(
            "Novi Sad tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Art,
            2500,
            DateTime.UtcNow.AddDays(10),
            2);

        tourRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(tour);

        tourRepositoryMock
            .Setup(x => x.AddKeyPointAsync(It.IsAny<KeyPoint>()))
            .Returns(Task.CompletedTask);

        var command = new AddKeyPointCommand
        {
            TourId = 1,
            GuideId = 2,
            Name = "Petrovaradin Fortress",
            Description = "Historical fortress.",
            ImageUrl = "images/fortress.jpg",
            Latitude = 45.2520,
            Longitude = 19.8625
        };

        var handler = new AddKeyPointHandler(tourRepositoryMock.Object);

        var result = await handler.Handle(command);

        Assert.True(result.Success);
        Assert.Null(result.Error);

        tourRepositoryMock.Verify(
            x => x.AddKeyPointAsync(It.Is<KeyPoint>(kp =>
                kp.TourId == 1 &&
                kp.Name == "Petrovaradin Fortress" &&
                kp.Description == "Historical fortress." &&
                kp.ImageUrl == "images/fortress.jpg" &&
                kp.Latitude == 45.2520 &&
                kp.Longitude == 19.8625)),
            Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Tour_Does_Not_Exist()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();

        tourRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Tour?)null);

        var command = CreateValidCommand();

        var handler = new AddKeyPointHandler(tourRepositoryMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Tour not found.", result.Error);

        tourRepositoryMock.Verify(x => x.AddKeyPointAsync(It.IsAny<KeyPoint>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Tour_Does_Not_Belong_To_Guide()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();

        var tour = new Tour(
            "Novi Sad tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Art,
            2500,
            DateTime.UtcNow.AddDays(10),
            99);

        tourRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(tour);

        var command = CreateValidCommand();

        var handler = new AddKeyPointHandler(tourRepositoryMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Tour does not belong to guide.", result.Error);

        tourRepositoryMock.Verify(x => x.AddKeyPointAsync(It.IsAny<KeyPoint>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_KeyPoint_Data_Is_Invalid()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();

        var tour = new Tour(
            "Novi Sad tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Art,
            2500,
            DateTime.UtcNow.AddDays(10),
            2);

        tourRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(tour);

        var command = CreateValidCommand();
        command.Name = "";

        var handler = new AddKeyPointHandler(tourRepositoryMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Key point name is required.", result.Error);

        tourRepositoryMock.Verify(x => x.AddKeyPointAsync(It.IsAny<KeyPoint>()), Times.Never);
    }

    private static AddKeyPointCommand CreateValidCommand()
    {
        return new AddKeyPointCommand
        {
            TourId = 1,
            GuideId = 2,
            Name = "Petrovaradin Fortress",
            Description = "Historical fortress.",
            ImageUrl = "images/fortress.jpg",
            Latitude = 45.2520,
            Longitude = 19.8625
        };
    }
}