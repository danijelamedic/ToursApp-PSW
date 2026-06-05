using Moq;
using ToursApp.Tours.Application.Features.Tours.ResolveTourProblems;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.ReportTourProblems;

public class ResolveTourProblemHandlerTests
{
    [Fact]
    public async Task Should_ResolveProblem_WhenGuideOwnsTour()
    {
        var repository = new Mock<ITourProblemRepository>();
        var tourRepository = new Mock<ITourRepository>();

        var problem = new TourProblem(
            tourId: 25,
            touristId: 5,
            title: "Problem",
            description: "Opis problema");

        repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(problem);

        tourRepository
            .Setup(x => x.IsGuideOwnerOfTourAsync(10, 25))
            .ReturnsAsync(true);

        var handler = new ResolveTourProblemHandler(
            repository.Object,
            tourRepository.Object);

        await handler.Handle(new ResolveTourProblemCommand(
            problemId: 1,
            guideId: 10));

        Assert.Equal(TourProblemStatus.Resolved, problem.Status);
        Assert.Equal(2, problem.StatusEvents.Count);

        var statusEvent = problem.StatusEvents.Last();

        Assert.Equal(TourProblemStatus.Pending, statusEvent.OldStatus);
        Assert.Equal(TourProblemStatus.Resolved, statusEvent.NewStatus);
        Assert.True(statusEvent.CreatedAt <= DateTime.UtcNow);

        repository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_WhenProblemDoesNotExist()
    {
        var repository = new Mock<ITourProblemRepository>();
        var tourRepository = new Mock<ITourRepository>();

        repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((TourProblem?)null);

        var handler = new ResolveTourProblemHandler(
            repository.Object,
            tourRepository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new ResolveTourProblemCommand(1, 10)));

        repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task Should_Throw_WhenGuideDoesNotOwnTour()
    {
        var repository = new Mock<ITourProblemRepository>();
        var tourRepository = new Mock<ITourRepository>();

        var problem = new TourProblem(
            tourId: 25,
            touristId: 5,
            title: "Problem",
            description: "Opis problema");

        repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(problem);

        tourRepository
            .Setup(x => x.IsGuideOwnerOfTourAsync(10, 25))
            .ReturnsAsync(false);

        var handler = new ResolveTourProblemHandler(
            repository.Object,
            tourRepository.Object);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(new ResolveTourProblemCommand(1, 10)));

        repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }
}