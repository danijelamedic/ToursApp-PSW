using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToursApp.Shopping.Application.Features.AddTourToCart;

namespace ToursApp.API.Controllers.Shopping;

[ApiController]
[Route("api/cart")]
[Authorize(Roles = "Tourist")]
public class CartController : ControllerBase
{
    private readonly AddTourToCartHandler _addTourToCartHandler;

    public CartController(AddTourToCartHandler addTourToCartHandler)
    {
        _addTourToCartHandler = addTourToCartHandler;
    }

    [HttpPost("{tourId:long}")]
    public async Task<IActionResult> AddToCart(long tourId)
    {
        var touristIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!long.TryParse(touristIdClaim, out var touristId))
        {
            return Unauthorized();
        }

        try
        {
            await _addTourToCartHandler.Handle(
                new AddTourToCartCommand(touristId, tourId));

            return Ok(new { message = "Tour added to cart." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}