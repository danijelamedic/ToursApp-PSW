using ToursApp.Tours.Core.Domain.Tours.Enums;
using ToursApp.Tours.Core.Domain.Tours;
using FluentAssertions;

namespace ToursApp.Tours.Tests.Domain.Tours;

public class TourTests
{
    [Fact]
    public void Creates_tour_in_draft_status()
    {
        var tour = new Tour(
            "Novi Sad walking tour",
            "Tour through the city center.",
            TourDifficulty.Easy,
            TourCategory.Art,
            2500,
            DateTime.UtcNow.AddDays(10),
            1);

        Assert.Equal("Novi Sad walking tour", tour.Name);
        Assert.Equal("Tour through the city center.", tour.Description);
        Assert.Equal(TourDifficulty.Easy, tour.Difficulty);
        Assert.Equal(TourCategory.Art, tour.Category);
        Assert.Equal(2500, tour.Price);
        Assert.Equal(1, tour.GuideId);
        Assert.Equal(TourStatus.Draft, tour.Status);
    }

    [Fact]
    public void Throws_exception_when_name_is_empty()
    {
        Assert.Throws<ArgumentException>(() =>
            new Tour(
                "",
                "Description",
                TourDifficulty.Easy,
                TourCategory.Nature,
                1000,
                DateTime.UtcNow.AddDays(10),
                1));
    }

    [Fact]
    public void Throws_exception_when_description_is_empty()
    {
        Assert.Throws<ArgumentException>(() =>
            new Tour(
                "Tour name",
                "",
                TourDifficulty.Easy,
                TourCategory.Nature,
                1000,
                DateTime.UtcNow.AddDays(10),
                1));
    }

    [Fact]
    public void Throws_exception_when_price_is_negative()
    {
        Assert.Throws<ArgumentException>(() =>
            new Tour(
                "Tour name",
                "Description",
                TourDifficulty.Easy,
                TourCategory.Nature,
                -1,
                DateTime.UtcNow.AddDays(10),
                1));
    }

    [Fact]
    public void Throws_exception_when_guide_id_is_invalid()
    {
        Assert.Throws<ArgumentException>(() =>
            new Tour(
                "Tour name",
                "Description",
                TourDifficulty.Easy,
                TourCategory.Nature,
                1000,
                DateTime.UtcNow.AddDays(10),
                0));
    }

    [Fact]
    public void RequestReplacement_Should_Set_Status_To_ReplacementRequested()
    {
        var tour = CreatePublishedTour();

        tour.RequestReplacement(1);

        tour.Status.Should().Be(TourStatus.ReplacementRequested);
    }

    [Fact]
    public void RequestReplacement_Should_Throw_When_Guide_Is_Not_Owner()
    {
        var tour = CreatePublishedTour();

        var action = () => tour.RequestReplacement(999);

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void TakeReplacement_Should_Change_Guide_And_Publish_Tour()
    {
        var tour = CreatePublishedTour();

        tour.RequestReplacement(1);

        tour.TakeReplacement(2);

        tour.GuideId.Should().Be(2);
        tour.Status.Should().Be(TourStatus.Published);
    }

    [Fact]
    public void Cancel_Should_Set_Status_To_Cancelled()
    {
        var tour = CreatePublishedTour();

        tour.Cancel();

        tour.Status.Should().Be(TourStatus.Cancelled);
    }

    private static Tour CreatePublishedTour()
    {
        var tour = new Tour(
            "Novi Sad walking tour",
            "Tour through the city center.",
            TourDifficulty.Easy,
            TourCategory.Art,
            2500,
            DateTime.UtcNow.AddDays(10),
            1);

        tour.AddKeyPoint(new KeyPoint(
            "Start point",
            "First key point",
            "image1.jpg",
            45.2671,
            19.8335,
            1));

        tour.AddKeyPoint(new KeyPoint(
            "End point",
            "Second key point",
            "image2.jpg",
            45.2680,
            19.8340,
            1));

        tour.Publish();

        return tour;
    }
}