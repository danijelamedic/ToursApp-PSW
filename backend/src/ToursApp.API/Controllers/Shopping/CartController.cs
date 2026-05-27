using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToursApp.Shopping.Application.Features.Cart.AddTourToCart;
using ToursApp.Shopping.Application.Features.Cart.GetCart;
using ToursApp.Shopping.Application.Features.Cart.RemoveFromCart;

namespace ToursApp.API.Controllers.Shopping;

[ApiController]
[Route("api/cart")]
[Authorize(Roles = "Tourist")]
public class CartController : ControllerBase
{
    private readonly AddTourToCartHandler _addTourToCartHandler;
    private readonly GetCartHandler _getCartHandler;
    private readonly RemoveFromCartHandler _removeFromCartHandler;

    public CartController(
            AddTourToCartHandler addTourToCartHandler,
            GetCartHandler getCartHandler,
            RemoveFromCartHandler removeFromCartHandler)
    {
        _addTourToCartHandler = addTourToCartHandler;
        _getCartHandler = getCartHandler;
        _removeFromCartHandler = removeFromCartHandler;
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


    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var touristIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!long.TryParse(touristIdClaim, out var touristId))
        {
            return Unauthorized();
        }

        var cart = await _getCartHandler.Handle(new GetCartQuery(touristId));

        return Ok(cart);
    }


    [HttpDelete("{tourId:long}")]
    public async Task<IActionResult> RemoveFromCart(long tourId)
    {
        var touristIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!long.TryParse(touristIdClaim, out var touristId))
        {
            return Unauthorized();
        }

        try
        {
            await _removeFromCartHandler.Handle(
                new RemoveFromCartCommand(touristId, tourId));

            return Ok(new { message = "Tour removed from cart." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}