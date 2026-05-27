using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToursApp.Shopping.Application.Features.Purchase.ConfirmPurchase;
using ToursApp.Shopping.Application.Features.Purchase.GetMyPurchasedTours;

namespace ToursApp.API.Controllers.Shopping;

[ApiController]
[Route("api/purchases")]
[Authorize(Roles = "Tourist")]
public class PurchasesController : ControllerBase
{
    private readonly ConfirmPurchaseHandler _confirmPurchaseHandler;
    private readonly GetMyPurchasedToursHandler _getMyPurchasedToursHandler;

    public PurchasesController(ConfirmPurchaseHandler confirmPurchaseHandler, GetMyPurchasedToursHandler getMyPurchasedToursHandler)
    {
        _confirmPurchaseHandler = confirmPurchaseHandler;
        _getMyPurchasedToursHandler = getMyPurchasedToursHandler;
    }

    [HttpPost("confirm")]
    public async Task<ActionResult<ConfirmPurchaseResponse>> ConfirmPurchase(
        [FromBody] ConfirmPurchaseRequest request)
    {
        var touristId = GetCurrentUserId();

        var response = await _confirmPurchaseHandler.HandleAsync(new ConfirmPurchaseCommand
        {
            TouristId = touristId,
            UseBonusPoints = request.UseBonusPoints
        });

        return Ok(response);
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(userIdClaim))
            throw new UnauthorizedAccessException("User id not found in token.");

        return long.Parse(userIdClaim);
    }

    [HttpGet("my")]
    public async Task<ActionResult<IReadOnlyCollection<PurchasedTourResponse>>> GetMyPurchasedTours()
    {
        var touristId = GetCurrentUserId();

        var response = await _getMyPurchasedToursHandler.HandleAsync(touristId);

        return Ok(response);
    }
}

public class ConfirmPurchaseRequest
{
    public bool UseBonusPoints { get; set; }
}