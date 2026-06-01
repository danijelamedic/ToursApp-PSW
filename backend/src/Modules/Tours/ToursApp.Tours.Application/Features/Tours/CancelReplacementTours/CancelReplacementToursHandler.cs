using ToursApp.Tours.Application.Interfaces;
using ToursApp.Shopping.Application.Interfaces;
using ToursApp.BuildingBlocks.Core.Emails;

namespace ToursApp.Tours.Application.Features.Tours.CancelReplacementTours;

public class CancelReplacementToursHandler
{
    private readonly ITourRepository _tourRepository;
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly IUserBonusPointsService _bonusPointsService;
    private readonly IEmailService _emailService;
    private readonly IUserCatalog _userCatalog;

    public CancelReplacementToursHandler(
        ITourRepository tourRepository,
        IPurchaseRepository purchaseRepository,
        IUserBonusPointsService bonusPointsService,
        IEmailService emailService,
        IUserCatalog userCatalog)
    {
        _tourRepository = tourRepository;
        _purchaseRepository = purchaseRepository;
        _bonusPointsService = bonusPointsService;
        _emailService = emailService;
        _userCatalog = userCatalog;
    }

    public async Task<CancelReplacementToursResult> Handle()
    {
        var tours = await _tourRepository.GetReplacementRequestedAsync();

        var cancellationLimit = DateTime.UtcNow.AddHours(24);

        var toursToCancel = tours
            .Where(tour => tour.Date <= cancellationLimit)
            .ToList();

        foreach (var tour in toursToCancel)
        {
            tour.Cancel();

            var touristIds = await _purchaseRepository.GetTouristIdsByTourIdAsync(tour.Id);

            foreach (var touristId in touristIds)
            {
                await _bonusPointsService.AddBonusPointsAsync(touristId, tour.Price);

                var user = await _userCatalog.GetUserInfoAsync(touristId);

                if (user is not null)
                {
                    var emailBody =
                        $"The tour '{tour.Name}' scheduled for {tour.Date:dd.MM.yyyy. HH:mm} has been cancelled.\n\n" +
                        $"You have received {tour.Price} bonus points that you can use for your next purchase.";

                    await _emailService.SendEmailAsync(
                        user.Email,
                        "Tour cancelled",
                        emailBody);
                }
            }

            await _tourRepository.UpdateAsync(tour);
        }

        return CancelReplacementToursResult.Ok(toursToCancel.Count);
    }
}