using Moq;
using ToursApp.Tours.Application.Features.Tours.GetReplacementRequests;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.GetReplacementRequests;

public class GetReplacementRequestsHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_Replacement_Requests()
    {
        var repositoryMock = new Mock<ITourRepository>();

        var tour = CreateReplacementRequestedTour();

        repositoryMock
            .Setup(repository => repository.GetReplacementRequestedAsync())
            .ReturnsAsync(new List<Tour> { tour });

        var handler = new GetReplacementRequestsHandler(repositoryMock.Object);

        var result = await handler.Handle();

        Assert.True(result.Success);
        Assert.Single(result.Requests);
        Assert.Equal(tour.Id, result.Requests[0].Id);
        Assert.Equal(tour.Name, result.Requests[0].Name);
        Assert.Equal(tour.Date, result.Requests[0].Date);
        Assert.Equal(tour.Price, result.Requests[0].Price);
        Assert.Equal(tour.GuideId, result.Requests[0].GuideId);
    }

    private static Tour CreateReplacementRequestedTour()
    {
        var tour = new Tour(
            "Test Tour",
            "Description",
            TourDifficulty.Easy,
            TourCategory.Art,
            1000,
            DateTime.UtcNow.AddDays(5),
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