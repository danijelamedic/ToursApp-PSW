using Moq;
using ToursApp.Tours.Application.Features.Tours.ReturnProblemToGuide;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.ReturnProblemToGuide;

public class ReturnProblemToGuideHandlerTests
{
    [Fact]
    public async Task Should_ReturnProblemToGuide()
    {
        var repository = new Mock<ITourProblemRepository>();

        var problem = new TourProblem(25, 5, "Problem", "Opis");
        problem.SendToReview();

        repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(problem);

        var handler = new ReturnProblemToGuideHandler(repository.Object);

        await handler.Handle(new ReturnProblemToGuideCommand(1));

        Assert.Equal(TourProblemStatus.Pending, problem.Status);

        Assert.Equal(3, problem.StatusEvents.Count);

        var statusEvent = problem.StatusEvents.Last();

        Assert.Equal(TourProblemStatus.InReview, statusEvent.OldStatus);
        Assert.Equal(TourProblemStatus.Pending, statusEvent.NewStatus);
        Assert.True(statusEvent.CreatedAt <= DateTime.UtcNow);

        repository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_WhenProblemIsNotInReview()
    {
        var repository = new Mock<ITourProblemRepository>();

        var problem = new TourProblem(25, 5, "Problem", "Opis");

        repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(problem);

        var handler = new ReturnProblemToGuideHandler(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new ReturnProblemToGuideCommand(1)));

        Assert.Equal(TourProblemStatus.Pending, problem.Status);
        Assert.Single(problem.StatusEvents);

        repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task Should_Throw_WhenProblemDoesNotExist()
    {
        var repository = new Mock<ITourProblemRepository>();

        repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((TourProblem?)null);

        var handler = new ReturnProblemToGuideHandler(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new ReturnProblemToGuideCommand(1)));

        repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }
}