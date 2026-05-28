using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ToursApp.BuildingBlocks.Core.Emails;
using ToursApp.Shopping.Application.Interfaces;

namespace ToursApp.Shopping.Infrastructure.BackgroundServices;

public class TourReminderBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public TourReminderBackgroundService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();

            var purchaseRepository =
                scope.ServiceProvider.GetRequiredService<IPurchaseRepository>();

            var tourCatalog =
                scope.ServiceProvider.GetRequiredService<ITourCatalog>();

            var userCatalog =
                scope.ServiceProvider.GetRequiredService<IUserCatalog>();

            var emailService =
                scope.ServiceProvider.GetRequiredService<IEmailService>();

            var purchases =
                await purchaseRepository.GetPurchasesWithoutReminderAsync();

            var now = DateTime.UtcNow;

            foreach (var purchase in purchases)
            {
                var tourIds = purchase.Items
                    .Select(i => i.TourId)
                    .ToList();

                var tours =
                    await tourCatalog.GetTourInfoAsync(tourIds);

                var toursForReminder = tours
                    .Where(t =>
                        t.Date >= now.AddHours(48) &&
                        t.Date <= now.AddHours(49))
                    .ToList();

                if (!toursForReminder.Any())
                    continue;

                var user =
                    await userCatalog.GetUserInfoAsync(purchase.TouristId);

                if (user is null)
                    continue;

                var body =
                    "Reminder for your upcoming tours:\n\n";

                foreach (var tour in toursForReminder)
                {
                    body +=
                        $"Tour: {tour.Name}\n" +
                        $"Date: {tour.Date:dd.MM.yyyy. HH:mm}\n" +
                        $"Price: {tour.Price}\n\n";
                }

                await emailService.SendEmailAsync(
                    user.Email,
                    "Tour reminder",
                    body);

                purchase.MarkReminderAsSent();
                await purchaseRepository.UpdateAsync(purchase);
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}