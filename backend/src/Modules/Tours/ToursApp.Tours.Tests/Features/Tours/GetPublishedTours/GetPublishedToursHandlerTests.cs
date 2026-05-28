using Moq;
using ToursApp.Tours.Application.Features.Tours.GetPublishedTours;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.GetPublishedTours;

public class GetPublishedToursHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_Published_Tours()
    {
        var tourRepositoryMock = new Mock<ITourRepository>();

        var tour1 = new Tour(
            "Published tour 1",
            "Description 1",
            TourDifficulty.Easy,
            TourCategory.Nature,
            20,
            DateTime.UtcNow.AddDays(5),
            1);

        var tour2 = new Tour(
            "Published tour 2",
            "Description 2",
            TourDifficulty.Medium,
            TourCategory.Art,
            30,
            DateTime.UtcNow.AddDays(10),
            2);

        tour1.AddKeyPoint(new KeyPoint(
            "Point 1",
            "Description 1",
            "/images/point1.jpg",
            45.2671,
            19.8335,
            1));

        tour1.AddKeyPoint(new KeyPoint(
            "Point 2",
            "Description 2",
            "/images/point2.jpg",
            45.2600,
            19.8400,
            1));

        tour2.AddKeyPoint(new KeyPoint(
            "Point 3",
            "Description 3",
            "/images/point3.jpg",
            45.2500,
            19.8500,
            2));

        tour2.AddKeyPoint(new KeyPoint(
            "Point 4",
            "Description 4",
            "/images/point4.jpg",
            45.2400,
            19.8600,
            2));

        tour1.Publish();
        tour2.Publish();

        tourRepositoryMock
            .Setup(x => x.GetPublishedAsync())
            .ReturnsAsync(new List<Tour> { tour1, tour2 });

        var handler = new GetPublishedToursHandler(tourRepositoryMock.Object);

        var result = await handler.Handle();

        Assert.Equal(2, result.Count);
        Assert.All(result, tour => Assert.Equal(TourStatus.Published.ToString(), tour.Status));
        Assert.All(result, tour => Assert.Equal(2, tour.KeyPoints.Count));

        tourRepositoryMock.Verify(x => x.GetPublishedAsync(), Times.Once);
    }
}