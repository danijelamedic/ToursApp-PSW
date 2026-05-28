using Microsoft.EntityFrameworkCore;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;
using ToursApp.Tours.Infrastructure.Data;
using ToursApp.Tours.Infrastructure.Repositories;

namespace ToursApp.Tours.Tests.Infrastructure.Repositories;

public class TourRepositoryTests
{
    private static ToursDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ToursDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ToursDbContext(options);
    }

    [Fact]
    public async Task GetByGuideIdAsync_ReturnsOnlyToursForSelectedGuide()
    {
        using var dbContext = CreateDbContext();
        var repository = new TourRepository(dbContext);

        var guideId = 1L;
        var otherGuideId = 2L;

        var tour1 = new Tour(
            "Novi Sad tour",
            "City walk",
            TourDifficulty.Easy,
            TourCategory.Art,
            20,
            DateTime.UtcNow.AddDays(5),
            guideId);

        var tour2 = new Tour(
            "Fruška gora tour",
            "Nature tour",
            TourDifficulty.Medium,
            TourCategory.Nature,
            30,
            DateTime.UtcNow.AddDays(10),
            guideId);

        var otherGuideTour = new Tour(
            "Belgrade tour",
            "Other guide tour",
            TourDifficulty.Easy,
            TourCategory.Art,
            25,
            DateTime.UtcNow.AddDays(7),
            otherGuideId);

        await repository.AddAsync(tour1);
        await repository.AddAsync(tour2);
        await repository.AddAsync(otherGuideTour);

        var result = await repository.GetByGuideIdAsync(guideId);

        Assert.Equal(2, result.Count);
        Assert.All(result, tour => Assert.Equal(guideId, tour.GuideId));
        Assert.DoesNotContain(result, tour => tour.GuideId == otherGuideId);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsTourWithKeyPoints()
    {
        using var dbContext = CreateDbContext();
        var repository = new TourRepository(dbContext);

        var tour = new Tour(
            "Test tour",
            "Test description",
            TourDifficulty.Easy,
            TourCategory.Nature,
            50,
            DateTime.UtcNow.AddDays(5),
            1);

        await repository.AddAsync(tour);

        var keyPoint1 = new KeyPoint(
            "Point 1",
            "Description 1",
            "/images/point1.jpg",
            45.2671,
            19.8335,
            tour.Id);

        var keyPoint2 = new KeyPoint(
            "Point 2",
            "Description 2",
            "/images/point2.jpg",
            45.2600,
            19.8400,
            tour.Id);

        await repository.AddKeyPointAsync(keyPoint1);
        await repository.AddKeyPointAsync(keyPoint2);

        var result = await repository.GetByIdAsync(tour.Id);

        Assert.NotNull(result);
        Assert.Equal(tour.Id, result.Id);
        Assert.Equal(2, result.KeyPoints.Count);
    }

    [Fact]
    public async Task GetPublishedAsync_ReturnsOnlyPublishedTours()
    {
        using var dbContext = CreateDbContext();
        var repository = new TourRepository(dbContext);

        var draftTour = new Tour(
            "Draft tour",
            "Draft description",
            TourDifficulty.Easy,
            TourCategory.Art,
            20,
            DateTime.UtcNow.AddDays(5),
            1);

        var publishedTour1 = new Tour(
            "Published tour 1",
            "Published description 1",
            TourDifficulty.Medium,
            TourCategory.Nature,
            30,
            DateTime.UtcNow.AddDays(10),
            1);

        var publishedTour2 = new Tour(
            "Published tour 2",
            "Published description 2",
            TourDifficulty.Hard,
            TourCategory.Sport,
            40,
            DateTime.UtcNow.AddDays(15),
            2);

        await repository.AddAsync(draftTour);
        await repository.AddAsync(publishedTour1);
        await repository.AddAsync(publishedTour2);

        publishedTour1.AddKeyPoint(new KeyPoint(
    "Point 1",
    "Description 1",
    "/images/point1.jpg",
    45.2671,
    19.8335,
    publishedTour1.Id));

        publishedTour1.AddKeyPoint(new KeyPoint(
            "Point 2",
            "Description 2",
            "/images/point2.jpg",
            45.2600,
            19.8400,
            publishedTour1.Id));

        publishedTour2.AddKeyPoint(new KeyPoint(
            "Point 3",
            "Description 3",
            "/images/point3.jpg",
            45.2500,
            19.8500,
            publishedTour2.Id));

        publishedTour2.AddKeyPoint(new KeyPoint(
            "Point 4",
            "Description 4",
            "/images/point4.jpg",
            45.2400,
            19.8600,
            publishedTour2.Id));

        publishedTour1.Publish();
        publishedTour2.Publish();

        await repository.UpdateAsync(publishedTour1);
        await repository.UpdateAsync(publishedTour2);

        var result = await repository.GetPublishedAsync();

        Assert.Equal(2, result.Count);
        Assert.All(result, tour => Assert.Equal(TourStatus.Published, tour.Status));
        Assert.DoesNotContain(result, tour => tour.Status == TourStatus.Draft);
        Assert.All(result, tour => Assert.Equal(2, tour.KeyPoints.Count));
    }
}