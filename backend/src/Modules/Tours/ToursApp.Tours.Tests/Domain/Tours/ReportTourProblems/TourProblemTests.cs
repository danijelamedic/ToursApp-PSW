using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Tests.Domain.Tours.ReportTourProblems;

public class TourProblemTests
{
    [Fact]
    public void Create_ShouldCreateProblemWithPendingStatus()
    {
        var problem = new TourProblem(
            tourId: 1,
            touristId: 10,
            title: "Problem sa turom",
            description: "Opis problema"
        );

        Assert.Equal(1, problem.TourId);
        Assert.Equal(10, problem.TouristId);
        Assert.Equal("Problem sa turom", problem.Title);
        Assert.Equal("Opis problema", problem.Description);
        Assert.Equal(TourProblemStatus.Pending, problem.Status);
        Assert.Single(problem.StatusEvents);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ShouldThrow_WhenTitleIsEmpty(string title)
    {
        Assert.Throws<ArgumentException>(() =>
            new TourProblem(1, 10, title, "Opis problema"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ShouldThrow_WhenDescriptionIsEmpty(string description)
    {
        Assert.Throws<ArgumentException>(() =>
            new TourProblem(1, 10, "Problem", description));
    }

    [Fact]
    public void Resolve_ShouldChangeStatusToResolved()
    {
        var problem = CreateProblem();

        problem.Resolve();

        Assert.Equal(TourProblemStatus.Resolved, problem.Status);
        Assert.Equal(2, problem.StatusEvents.Count);
    }

    [Fact]
    public void SendToReview_ShouldChangeStatusToInReview()
    {
        var problem = CreateProblem();

        problem.SendToReview();

        Assert.Equal(TourProblemStatus.InReview, problem.Status);
        Assert.Equal(2, problem.StatusEvents.Count);
    }

    [Fact]
    public void ReturnToPending_ShouldChangeStatusToPending()
    {
        var problem = CreateProblem();
        problem.SendToReview();

        problem.ReturnToPending();

        Assert.Equal(TourProblemStatus.Pending, problem.Status);
        Assert.Equal(3, problem.StatusEvents.Count);
    }

    [Fact]
    public void Reject_ShouldChangeStatusToRejected()
    {
        var problem = CreateProblem();
        problem.SendToReview();

        problem.Reject();

        Assert.Equal(TourProblemStatus.Rejected, problem.Status);
        Assert.Equal(3, problem.StatusEvents.Count);
    }

    [Fact]
    public void SendToReview_ShouldThrow_WhenProblemIsResolved()
    {
        var problem = CreateProblem();

        problem.Resolve();

        Assert.Throws<InvalidOperationException>(() => problem.SendToReview());
    }

    [Fact]
    public void Resolve_ShouldThrow_WhenProblemIsInReview()
    {
        var problem = CreateProblem();

        problem.SendToReview();

        Assert.Throws<InvalidOperationException>(() => problem.Resolve());
    }

    private static TourProblem CreateProblem()
    {
        return new TourProblem(
            tourId: 1,
            touristId: 10,
            title: "Problem",
            description: "Opis problema"
        );
    }
}