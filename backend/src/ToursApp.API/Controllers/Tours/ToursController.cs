using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToursApp.Tours.Application.Features.Tours.CreateTour;
using ToursApp.API.Controllers.Tours.Requests;
using ToursApp.Tours.Application.Features.Tours.AddKeyPoint;

namespace ToursApp.API.Controllers.Tours;

[ApiController]
[Route("api/tours")]
public class ToursController : ControllerBase
{
    private readonly CreateTourHandler _createTourHandler;
    private readonly AddKeyPointHandler _addKeyPointHandler;

    public ToursController(CreateTourHandler createTourHandler, AddKeyPointHandler addKeyPointHandler)
    {
        _createTourHandler = createTourHandler;
        _addKeyPointHandler = addKeyPointHandler;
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


    [Authorize(Roles = "Guide")]
    [HttpPost("{tourId:long}/keypoints")]
    public async Task<IActionResult> AddKeyPoint(long tourId, [FromBody] AddKeyPointRequest request)
    {
        var guideIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!long.TryParse(guideIdClaim, out var guideId))
        {
            return Unauthorized();
        }

        var command = new AddKeyPointCommand
        {
            TourId = tourId,
            GuideId = guideId,
            Name = request.Name,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        var result = await _addKeyPointHandler.Handle(command);

        if (!result.Success)
            return BadRequest(result.Error);

        return Ok(result);
    }
}