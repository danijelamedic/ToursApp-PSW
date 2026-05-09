namespace ToursApp.API.DTOs;

public class TourResponseDTO
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; } = string.Empty;
    public int KeyPointCount { get; set; }
}