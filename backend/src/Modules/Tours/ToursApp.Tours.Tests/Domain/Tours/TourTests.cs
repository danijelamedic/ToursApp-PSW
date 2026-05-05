using ToursApp.Tours.Core.Domain.Tours.Enums;
using ToursApp.Tours.Core.Domain.Tours;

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
}