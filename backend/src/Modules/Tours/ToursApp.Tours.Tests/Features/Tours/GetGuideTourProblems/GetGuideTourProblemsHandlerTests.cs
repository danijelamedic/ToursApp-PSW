using Moq;
using ToursApp.Tours.Application.Features.Tours.GetGuideTourProblems;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Tests.Features.Tours.GetGuideTourProblems;

public class GetGuideTourProblemsHandlerTests
{
    [Fact]
    public async Task Should_ReturnProblemsForGuideTours()
    {
        var repository = new Mock<ITourProblemRepository>();

        var problems = new List<TourProblem>
        {
            new TourProblem(25, 5, "Problem 1", "Opis 1"),
            new TourProblem(26, 6, "Problem 2", "Opis 2")
        };

        repository
            .Setup(x => x.GetByGuideIdAsync(10))
            .ReturnsAsync(problems);

        var handler = new GetGuideTourProblemsHandler(repository.Object);

        var result = await handler.Handle(new GetGuideTourProblemsCommand(10));

        Assert.True(result.Success);
        Assert.Equal(2, result.Problems.Count);
        Assert.Contains(result.Problems, p => p.Title == "Problem 1");
        Assert.Contains(result.Problems, p => p.Title == "Problem 2");
    }
}