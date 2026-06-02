using ToursApp.BuildingBlocks.Core.Emails;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Users.Application.Interfaces;

namespace ToursApp.Tours.Infrastructure.Services;

public class TourRecommendationService : ITourRecommendationService
{
    private readonly ITourRepository _tourRepository;
    private readonly IUserRepository _userRepository;
    private readonly IEmailService _emailService;

    public TourRecommendationService(
        ITourRepository tourRepository,
        IUserRepository userRepository,
        IEmailService emailService)
    {
        _tourRepository = tourRepository;
        _userRepository = userRepository;
        _emailService = emailService;
    }

    public async Task SendRecommendationsAsync(long tourId)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId);

        if (tour == null)
            return;

        var tourists = await _userRepository.GetTouristsForRecommendationsAsync();

        var matchingTourists = tourists
            .Where(tourist =>
                tourist.WantsRecommendations &&
                tourist.Interests.Any(i => i.Interest.ToString() == tour.Category.ToString()))
            .ToList();

        foreach (var tourist in matchingTourists)
        {
            var subject = $"New tour matching your interests: {tour.Name}";

            var body =
                $@"Hello {tourist.FirstName},

                A new tour matching your interests has been published.

                Tour: {tour.Name}
                Category: {tour.Category}
                Description: {tour.Description}
                Date: {tour.Date:dd.MM.yyyy HH:mm}
                Price: {tour.Price} RSD

                You can view and purchase this tour in the application.

                ToursApp";

            await _emailService.SendEmailAsync(tourist.Email, subject, body);
        }
    }
}