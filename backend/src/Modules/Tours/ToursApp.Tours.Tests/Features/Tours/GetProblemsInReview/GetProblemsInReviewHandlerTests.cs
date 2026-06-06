using Moq;
using ToursApp.Tours.Application.Features.Tours.GetProblemsInReview;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Tests.Features.Tours.GetProblemsInReview;

public class GetProblemsInReviewHandlerTests
{
    [Fact]
    public async Task Should_ReturnProblemsInReview()
    {
        var repository = new Mock<ITourProblemRepository>();

        var problem = new TourProblem(25, 5, "Problem", "Opis problema");
        problem.SendToReview();

        repository
            .Setup(x => x.GetInReviewAsync())
            .ReturnsAsync(new List<TourProblem> { problem });

        var handler = new GetProblemsInReviewHandler(repository.Object);

        var result = await handler.Handle();

        Assert.True(result.Success);
        Assert.Single(result.Problems);
        Assert.Equal("InReview", result.Problems[0].Status);
    }
}