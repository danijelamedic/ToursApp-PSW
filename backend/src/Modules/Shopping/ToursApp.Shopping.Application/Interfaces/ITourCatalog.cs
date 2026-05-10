namespace ToursApp.Shopping.Application.Interfaces;

public interface ITourCatalog
{
    Task<bool> IsPublishedAsync(long tourId);
}