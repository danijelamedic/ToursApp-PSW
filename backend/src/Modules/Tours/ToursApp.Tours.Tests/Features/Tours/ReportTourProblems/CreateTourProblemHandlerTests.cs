using Moq;
using ToursApp.Tours.Application.Features.ReportTourProblems;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;
using ToursApp.Tours.Application.Features.Tours.ResolveTourProblems;

namespace ToursApp.Tours.Tests.Features.ReportTourProblems;

public class CreateTourProblemHandlerTests
{
    [Fact]
    public async Task Should_CreateProblem_WhenTourWasPurchased()
    {
        var repository = new Mock<ITourProblemRepository>();
        var purchaseChecker = new Mock<IPurchaseChecker>();

        var command = new CreateTourProblemCommand(
            tourId: 1,
            touristId: 10,
            title: "Problem sa turom",
            description: "Opis problema"
        );

        purchaseChecker
            .Setup(x => x.HasPurchasedTourAsync(command.TouristId, command.TourId))
            .ReturnsAsync(true);

        var handler = new CreateTourProblemHandler(
            repository.Object,
            purchaseChecker.Object
        );

        await handler.Handle(command);

        repository.Verify(x => x.AddAsync(It.Is<TourProblem>(p =>
            p.TourId == command.TourId &&
            p.TouristId == command.TouristId &&
            p.Title == command.Title &&
            p.Description == command.Description
        )), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_WhenTourWasNotPurchased()
    {
        var repository = new Mock<ITourProblemRepository>();
        var purchaseChecker = new Mock<IPurchaseChecker>();

        var command = new CreateTourProblemCommand(
            tourId: 1,
            touristId: 10,
            title: "Problem sa turom",
            description: "Opis problema"
        );

        purchaseChecker
            .Setup(x => x.HasPurchasedTourAsync(command.TouristId, command.TourId))
            .ReturnsAsync(false);

        var handler = new CreateTourProblemHandler(
            repository.Object,
            purchaseChecker.Object
        );

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(command));

        repository.Verify(x => x.AddAsync(It.IsAny<TourProblem>()), Times.Never);
    }

    [Fact]
    public async Task Should_SaveProblemWithPendingStatus()
    {
        var repository = new Mock<ITourProblemRepository>();
        var purchaseChecker = new Mock<IPurchaseChecker>();

        purchaseChecker
            .Setup(x => x.HasPurchasedTourAsync(10, 1))
            .ReturnsAsync(true);

        var handler = new CreateTourProblemHandler(
            repository.Object,
            purchaseChecker.Object);

        await handler.Handle(new CreateTourProblemCommand(
            1,
            10,
            "Problem",
            "Opis"));

        repository.Verify(x =>
            x.AddAsync(It.Is<TourProblem>(
                p => p.Status == TourProblemStatus.Pending)),
            Times.Once);
    }
}