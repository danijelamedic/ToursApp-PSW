using Moq;
using ToursApp.Tours.Application.Features.Tours.GetTourProblemStatusHistory;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.GetTourProblemStatusHistory;

public class GetTourProblemStatusHistoryHandlerTests
{
    [Fact]
    public async Task Should_ReturnStatusHistory_WhenProblemExists()
    {
        var repository = new Mock<ITourProblemRepository>();

        var problem = new TourProblem(25, 5, "Problem", "Opis problema");
        problem.SendToReview();

        repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(problem);

        var handler = new GetTourProblemStatusHistoryHandler(repository.Object);

        var result = await handler.Handle(
            new GetTourProblemStatusHistoryCommand(1));

        Assert.True(result.Success);
        Assert.Equal(2, result.Events.Count);

        Assert.Equal("Pending", result.Events[0].OldStatus);
        Assert.Equal("Pending", result.Events[0].NewStatus);

        Assert.Equal("Pending", result.Events[1].OldStatus);
        Assert.Equal("InReview", result.Events[1].NewStatus);
    }

    [Fact]
    public async Task Should_Throw_WhenProblemDoesNotExist()
    {
        var repository = new Mock<ITourProblemRepository>();

        repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((TourProblem?)null);

        var handler = new GetTourProblemStatusHistoryHandler(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new GetTourProblemStatusHistoryCommand(1)));
    }
}