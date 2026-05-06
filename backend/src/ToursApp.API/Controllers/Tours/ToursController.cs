using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToursApp.Tours.Application.Features.Tours.CreateTour;
using ToursApp.Tours.Application.Features.Tours.AddKeyPoint;
using ToursApp.Tours.Application.Features.Tours.PublishTour;
using ToursApp.API.DTOs;

namespace ToursApp.API.Controllers.Tours;

[ApiController]
[Route("api/tours")]
public class ToursController : ControllerBase
{
    private readonly CreateTourHandler _createTourHandler;
    private readonly AddKeyPointHandler _addKeyPointHandler;
    private readonly PublishTourHandler _publishTourHandler;

    public ToursController(CreateTourHandler createTourHandler, AddKeyPointHandler addKeyPointHandler, PublishTourHandler publishTourHandler)
    {
        _createTourHandler = createTourHandler;
        _addKeyPointHandler = addKeyPointHandler;
        _publishTourHandler = publishTourHandler;
    }

    [HttpPost]
    [Authorize(Roles = "Guide")]
    public async Task<IActionResult> Create([FromBody] CreateTourRequestDTO request)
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

        return Ok(new { id = result.TourId });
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

    [Authorize(Roles = "Guide")]
    [HttpPost("{tourId:long}/publish")]
    public async Task<IActionResult> Publish(long tourId)
    {
        var guideIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!long.TryParse(guideIdClaim, out var guideId))
        {
            return Unauthorized();
        }

        var command = new PublishTourCommand
        {
            TourId = tourId,
            GuideId = guideId
        };

        var result = await _publishTourHandler.Handle(command);

        if (!result.Success)
            return BadRequest(result.Error);

        return Ok(result);
    }
}