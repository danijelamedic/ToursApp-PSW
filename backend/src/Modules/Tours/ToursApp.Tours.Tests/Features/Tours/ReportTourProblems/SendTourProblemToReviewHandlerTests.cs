using Moq;
using ToursApp.Tours.Application.Features.Tours.SendTourProblemToReview;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.ReportTourProblems;

public class SendTourProblemToReviewHandlerTests
{
    [Fact]
    public async Task Should_SendProblemToReview_WhenGuideOwnsTour()
    {
        var repository = new Mock<ITourProblemRepository>();
        var tourRepository = new Mock<ITourRepository>();

        var problem = new TourProblem(25, 5, "Problem", "Opis problema");

        repository.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(problem);
        tourRepository.Setup(x => x.IsGuideOwnerOfTourAsync(10, 25)).ReturnsAsync(true);

        var handler = new SendTourProblemToReviewHandler(repository.Object, tourRepository.Object);

        await handler.Handle(new SendTourProblemToReviewCommand(1, 10));

        Assert.Equal(TourProblemStatus.InReview, problem.Status);
        Assert.Equal(2, problem.StatusEvents.Count);

        var statusEvent = problem.StatusEvents.Last();

        Assert.Equal(TourProblemStatus.Pending, statusEvent.OldStatus);
        Assert.Equal(TourProblemStatus.InReview, statusEvent.NewStatus);
        Assert.True(statusEvent.CreatedAt <= DateTime.UtcNow);

        repository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_WhenProblemDoesNotExist()
    {
        var repository = new Mock<ITourProblemRepository>();
        var tourRepository = new Mock<ITourRepository>();

        repository.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((TourProblem?)null);

        var handler = new SendTourProblemToReviewHandler(repository.Object, tourRepository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new SendTourProblemToReviewCommand(1, 10)));

        repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task Should_Throw_WhenGuideDoesNotOwnTour()
    {
        var repository = new Mock<ITourProblemRepository>();
        var tourRepository = new Mock<ITourRepository>();

        var problem = new TourProblem(25, 5, "Problem", "Opis problema");

        repository.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(problem);
        tourRepository.Setup(x => x.IsGuideOwnerOfTourAsync(10, 25)).ReturnsAsync(false);

        var handler = new SendTourProblemToReviewHandler(repository.Object, tourRepository.Object);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(new SendTourProblemToReviewCommand(1, 10)));

        repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }
}