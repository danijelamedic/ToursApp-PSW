using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToursApp.Tours.Application.Features.Tours.CreateTour;

namespace ToursApp.API.Controllers.Tours;

[ApiController]
[Route("api/tours")]
public class ToursController : ControllerBase
{
    private readonly CreateTourHandler _createTourHandler;

    public ToursController(CreateTourHandler createTourHandler)
    {
        _createTourHandler = createTourHandler;
    }

    [HttpPost]
    [Authorize(Roles = "Guide")]
    public async Task<IActionResult> Create([FromBody] CreateTourRequest request)
    {
        var guideIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!long.TryParse(guideIdClaim, out var guideId))
        {
            return Unauthorized();
        }

        var command = new CreateTourCommand
        {
            Name = request.Name,
            Description = request.Description,
            Difficulty = request.Difficulty,
            Category = request.Category,
            Price = request.Price,
            Date = request.Date,
            GuideId = guideId
        };

        var result = await _createTourHandler.Handle(command);

        if (!result.Success)
        {
            return BadRequest(result.Error);
        }

        return Ok();
    }
}