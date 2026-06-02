using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ToursApp.Tours.Application.Features.Tours.CancelReplacementTours;

namespace ToursApp.Tours.Infrastructure.BackgroundServices;

public class TourCancellationBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public TourCancellationBackgroundService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();

            var handler = scope.ServiceProvider.GetRequiredService<CancelReplacementToursHandler>();

            await handler.Handle();

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}