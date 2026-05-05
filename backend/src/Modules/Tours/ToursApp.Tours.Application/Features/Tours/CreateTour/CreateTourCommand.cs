using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Application.Features.Tours.CreateTour;

public class CreateTourCommand
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TourDifficulty Difficulty { get; set; }
    public TourCategory Category { get; set; }
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
    public long GuideId { get; set; }
}