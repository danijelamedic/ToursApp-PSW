using Moq;
using ToursApp.Tours.Application.Features.Tours.RejectProblem;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.RejectProblem;

public class RejectProblemHandlerTests
{
    [Fact]
    public async Task Should_RejectProblem()
    {
        var repository = new Mock<ITourProblemRepository>();

        var problem = new TourProblem(25, 5, "Problem", "Opis");
        problem.SendToReview();

        repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(problem);

        var handler = new RejectProblemHandler(repository.Object);

        await handler.Handle(new RejectProblemCommand(1));

        Assert.Equal(TourProblemStatus.Rejected, problem.Status);
        Assert.Equal(3, problem.StatusEvents.Count);

        var statusEvent = problem.StatusEvents.Last();

        Assert.Equal(TourProblemStatus.InReview, statusEvent.OldStatus);
        Assert.Equal(TourProblemStatus.Rejected, statusEvent.NewStatus);
        Assert.True(statusEvent.CreatedAt <= DateTime.UtcNow);

        repository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_WhenProblemDoesNotExist()
    {
        var repository = new Mock<ITourProblemRepository>();

        repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((TourProblem?)null);

        var handler = new RejectProblemHandler(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new RejectProblemCommand(1)));

        repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task Should_Throw_WhenProblemIsNotInReview()
    {
        var repository = new Mock<ITourProblemRepository>();

        var problem = new TourProblem(25, 5, "Problem", "Opis");

        repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(problem);

        var handler = new RejectProblemHandler(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new RejectProblemCommand(1)));

        Assert.Equal(TourProblemStatus.Pending, problem.Status);
        Assert.Single(problem.StatusEvents);

        repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }
}