using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Application.Features.Tours.GetTourProblemStatusHistory;

public class TourProblemStatusHistoryItemDTO
{
    public TourProblemStatus OldStatus { get; set; }
    public TourProblemStatus NewStatus { get; set; }
    public DateTime CreatedAt { get; set; }
}