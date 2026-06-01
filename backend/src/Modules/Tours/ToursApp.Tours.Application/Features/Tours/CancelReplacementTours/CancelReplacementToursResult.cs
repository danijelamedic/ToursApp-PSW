namespace ToursApp.Tours.Application.Features.Tours.CancelReplacementTours;

public class CancelReplacementToursResult
{
    public bool Success { get; }
    public int CancelledCount { get; }

    private CancelReplacementToursResult(bool success, int cancelledCount)
    {
        Success = success;
        CancelledCount = cancelledCount;
    }

    public static CancelReplacementToursResult Ok(int cancelledCount)
    {
        return new CancelReplacementToursResult(true, cancelledCount);
    }
}