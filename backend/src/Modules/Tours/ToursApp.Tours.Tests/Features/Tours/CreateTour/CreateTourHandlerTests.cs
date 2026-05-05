using Moq;
using ToursApp.Tours.Application.Features.Tours.CreateTour;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.CreateTour;

public class CreateTourHandlerTests
{
    [Fact]
    public async Task Handle_Should_Create_Tour_When_Data_Is_Valid()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();

        tourRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Tour>()))
            .Returns(Task.CompletedTask);

        var command = new CreateTourCommand
        {
            Name = "Novi Sad walking tour",
            Description = "Tour through the city center.",
            Difficulty = TourDifficulty.Easy,
            Category = TourCategory.Art,
            Price = 2500,
            Date = DateTime.UtcNow.AddDays(10),
            GuideId = 2
        };

        var handler = new CreateTourHandler(tourRepositoryMock.Object);

        var result = await handler.Handle(command);

        Assert.True(result.Success);
        Assert.Null(result.Error);

        tourRepositoryMock.Verify(
            x => x.AddAsync(It.Is<Tour>(t =>
                t.Name == "Novi Sad walking tour" &&
                t.Description == "Tour through the city center." &&
                t.Difficulty == TourDifficulty.Easy &&
                t.Category == TourCategory.Art &&
                t.Price == 2500 &&
                t.GuideId == 2 &&
                t.Status == TourStatus.Draft)),
            Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Name_Is_Empty()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();

        var command = new CreateTourCommand
        {
            Name = "",
            Description = "Description",
            Difficulty = TourDifficulty.Easy,
            Category = TourCategory.Nature,
            Price = 1000,
            Date = DateTime.UtcNow.AddDays(10),
            GuideId = 2
        };

        var handler = new CreateTourHandler(tourRepositoryMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Tour name is required.", result.Error);

        tourRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Tour>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Description_Is_Empty()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();

        var command = new CreateTourCommand
        {
            Name = "Tour name",
            Description = "",
            Difficulty = TourDifficulty.Easy,
            Category = TourCategory.Nature,
            Price = 1000,
            Date = DateTime.UtcNow.AddDays(10),
            GuideId = 2
        };

        var handler = new CreateTourHandler(tourRepositoryMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Tour description is required.", result.Error);

        tourRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Tour>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Price_Is_Negative()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();

        var command = new CreateTourCommand
        {
            Name = "Tour name",
            Description = "Description",
            Difficulty = TourDifficulty.Easy,
            Category = TourCategory.Nature,
            Price = -1,
            Date = DateTime.UtcNow.AddDays(10),
            GuideId = 2
        };

        var handler = new CreateTourHandler(tourRepositoryMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Tour price cannot be negative.", result.Error);

        tourRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Tour>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_GuideId_Is_Invalid()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();

        var command = new CreateTourCommand
        {
            Name = "Tour name",
            Description = "Description",
            Difficulty = TourDifficulty.Easy,
            Category = TourCategory.Nature,
            Price = 1000,
            Date = DateTime.UtcNow.AddDays(10),
            GuideId = 0
        };

        var handler = new CreateTourHandler(tourRepositoryMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Guide id is required.", result.Error);

        tourRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Tour>()), Times.Never);
    }
}