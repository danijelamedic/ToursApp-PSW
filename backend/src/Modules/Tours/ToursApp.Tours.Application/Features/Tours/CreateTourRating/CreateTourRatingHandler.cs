using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Application.Tours.CreateTourRating;
using ToursApp.Tours.Application.Tours.Repositories;
using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Application.Features.Tours.CreateTourRating;

public class CreateTourRatingHandler
{
    private readonly ITourRatingRepository _ratingRepository;
    private readonly ITourRepository _tourRepository;
    private readonly IPurchaseChecker _purchaseChecker;

    public CreateTourRatingHandler(
        ITourRatingRepository ratingRepository,
        ITourRepository tourRepository,
        IPurchaseChecker purchaseChecker)
    {
        _ratingRepository = ratingRepository;
        _tourRepository = tourRepository;
        _purchaseChecker = purchaseChecker;
    }

    public async Task<CreateTourRatingResult> Handle(CreateTourRatingCommand command)
    {
        try
        {
            var tour = await _tourRepository.GetByIdAsync(command.TourId);

            if (tour == null)
                return CreateTourRatingResult.Fail("Tour not found.");

            var purchased = await _purchaseChecker.HasPurchasedTourAsync(
                command.TouristId,
                command.TourId);

            if (!purchased)
                return CreateTourRatingResult.Fail("Tour was not purchased.");

            if (tour.Date > DateTime.UtcNow)
                return CreateTourRatingResult.Fail("Tour has not finished yet.");

            if (DateTime.UtcNow > tour.Date.AddDays(7))
                return CreateTourRatingResult.Fail("Rating period expired.");

            var alreadyRated = await _ratingRepository.ExistsAsync(
                command.TourId,
                command.TouristId);

            if (alreadyRated)
                return CreateTourRatingResult.Fail("Tour already rated.");

            var rating = new TourRating(
                command.TourId,
                command.TouristId,
                command.Rating,
                command.Comment);

            await _ratingRepository.AddAsync(rating);

            return CreateTourRatingResult.Ok();
        }
        catch (ArgumentException ex)
        {
            return CreateTourRatingResult.Fail(ex.Message);
        }
    }
}