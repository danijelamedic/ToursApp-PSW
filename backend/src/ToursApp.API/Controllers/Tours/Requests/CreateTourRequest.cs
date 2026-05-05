using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.API.Controllers.Tours.Requests;

public class CreateTourRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TourDifficulty Difficulty { get; set; }
    public TourCategory Category { get; set; }
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
}