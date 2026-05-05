namespace ToursApp.Tours.Application.Features.Tours.PublishTour;

public class PublishTourCommand
{
    public long TourId { get; set; }
    public long GuideId { get; set; }
}