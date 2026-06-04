namespace ToursApp.Tours.Application.Features.ReportTourProblems;

public record CreateTourProblemCommand(
    long TourId,
    long TouristId,
    string Title,
    string Description
);