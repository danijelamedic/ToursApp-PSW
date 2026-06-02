using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToursApp.API.DTOs;
using ToursApp.Tours.Application.Features.Tours.AddKeyPoint;
using ToursApp.Tours.Application.Features.Tours.CreateTour;
using ToursApp.Tours.Application.Features.Tours.CreateTourRating;
using ToursApp.Tours.Application.Features.Tours.GetPublishedTourDetails;
using ToursApp.Tours.Application.Features.Tours.GetPublishedTours;
using ToursApp.Tours.Application.Features.Tours.GetReplacementRequests;
using ToursApp.Tours.Application.Features.Tours.PublishTour;
using ToursApp.Tours.Application.Features.Tours.RequestReplacement;
using ToursApp.Tours.Application.Features.Tours.TakeReplacement;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Application.Tours.CreateTourRating;

namespace ToursApp.API.Controllers.Tours;

[ApiController]
[Route("api/tours")]
public class ToursController : ControllerBase
{
    private readonly CreateTourHandler _createTourHandler;
    private readonly AddKeyPointHandler _addKeyPointHandler;
    private readonly PublishTourHandler _publishTourHandler;
    private readonly GetPublishedToursHandler _getPublishedToursHandler;
    private readonly GetPublishedTourDetailsHandler _getPublishedTourDetailsHandler;
    private readonly RequestReplacementHandler _requestReplacementHandler;
    private readonly GetReplacementRequestsHandler _getReplacementRequestsHandler;
    private readonly TakeReplacementHandler _takeReplacementHandler;
    private readonly CreateTourRatingHandler _createTourRatingHandler;
    private readonly ITourRepository _tourRepository;

    public ToursController(
        CreateTourHandler createTourHandler,
        AddKeyPointHandler addKeyPointHandler,
        PublishTourHandler publishTourHandler,
        ITourRepository tourRepository, 
        GetPublishedToursHandler getPublishedToursHandler,
        GetPublishedTourDetailsHandler getPublishedTourDetailsHandler,
        RequestReplacementHandler requestReplacementHandler,
        GetReplacementRequestsHandler getReplacementRequestsHandler,
        TakeReplacementHandler takeReplacementHandler,
        CreateTourRatingHandler createTourRatingHandler)
    {
        _createTourHandler = createTourHandler;
        _addKeyPointHandler = addKeyPointHandler;
        _publishTourHandler = publishTourHandler;
        _tourRepository = tourRepository;
        _getPublishedToursHandler = getPublishedToursHandler;
        _getPublishedTourDetailsHandler = getPublishedTourDetailsHandler;
        _requestReplacementHandler = requestReplacementHandler;
        _getReplacementRequestsHandler = getReplacementRequestsHandler;
        _takeReplacementHandler = takeReplacementHandler;
        _createTourRatingHandler = createTourRatingHandler;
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


    [HttpGet("{tourId:long}/keypoints")]
    [Authorize(Roles = "Guide")]
    public async Task<IActionResult> GetKeyPoints(long tourId)
    {
        var keyPoints = await _tourRepository.GetKeyPointsByTourIdAsync(tourId);

        var response = keyPoints.Select(kp => new KeyPointResponseDTO
        {
            Id = kp.Id,
            Name = kp.Name,
            Description = kp.Description,
            ImageUrl = kp.ImageUrl,
            Latitude = kp.Latitude,
            Longitude = kp.Longitude
        }).ToList();

        return Ok(response);
    }


    [HttpGet("my")]
    [Authorize(Roles = "Guide")]
    public async Task<IActionResult> GetMyTours()
    {
        var guideIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!long.TryParse(guideIdClaim, out var guideId))
        {
            return Unauthorized();
        }

        var tours = await _tourRepository.GetByGuideIdAsync(guideId);

        var response = tours.Select(t => new TourResponseDTO
        {
            Id = t.Id,
            Name = t.Name,
            Description = t.Description,
            Difficulty = t.Difficulty.ToString(),
            Category = t.Category.ToString(),
            Price = t.Price,
            Date = t.Date,
            Status = t.Status.ToString(),
            KeyPointCount = t.KeyPoints.Count
        }).ToList();

        return Ok(response);
    }


    [HttpGet("{tourId:long}")]
    [Authorize(Roles = "Guide")]
    public async Task<IActionResult> GetTourDetails(long tourId)
    {
        var guideIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!long.TryParse(guideIdClaim, out var guideId))
        {
            return Unauthorized();
        }

        var tour = await _tourRepository.GetByIdAsync(tourId);

        if (tour == null)
            return NotFound();

        if (tour.GuideId != guideId)
            return Forbid();

        var response = new
        {
            Id = tour.Id,
            Name = tour.Name,
            Description = tour.Description,
            Difficulty = tour.Difficulty.ToString(),
            Category = tour.Category.ToString(),
            Price = tour.Price,
            Date = tour.Date,
            Status = tour.Status.ToString(),
            KeyPoints = tour.KeyPoints.Select(kp => new
            {
                Id = kp.Id,
                Name = kp.Name,
                Description = kp.Description,
                ImageUrl = kp.ImageUrl,
                Latitude = kp.Latitude,
                Longitude = kp.Longitude
            })
        };

        return Ok(response);
    }


    [Authorize(Roles = "Guide")]
    [HttpPost("{tourId:long}/request-replacement")]
    public async Task<IActionResult> RequestReplacement(long tourId)
    {
        var guideIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!long.TryParse(guideIdClaim, out var guideId))
        {
            return Unauthorized();
        }

        var command = new RequestReplacementCommand(tourId, guideId);

        var result = await _requestReplacementHandler.Handle(command);

        if (!result.Success)
            return BadRequest(result.ErrorMessage);

        return Ok(result);
    }


    [Authorize(Roles = "Guide")]
    [HttpGet("replacement-requests")]
    public async Task<IActionResult> GetReplacementRequests()
    {
        var result = await _getReplacementRequestsHandler.Handle();

        if (!result.Success)
            return BadRequest(result.Error);

        return Ok(result.Requests);
    }


    [Authorize(Roles = "Guide")]
    [HttpPost("{tourId:long}/take-replacement")]
    public async Task<IActionResult> TakeReplacement(long tourId)
    {
        var guideIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!long.TryParse(guideIdClaim, out var guideId))
        {
            return Unauthorized();
        }

        var command = new TakeReplacementCommand(tourId, guideId);

        var result = await _takeReplacementHandler.Handle(command);

        if (!result.Success)
            return BadRequest(result.ErrorMessage);

        return Ok(result);
    }




    [HttpGet("published")]
    [Authorize(Roles = "Tourist")]
    public async Task<IActionResult> GetPublishedTours()
    {
        var tours = await _getPublishedToursHandler.Handle();

        return Ok(tours);
    }


    [HttpGet("published/{tourId:long}")]
    [Authorize(Roles = "Tourist")]
    public async Task<IActionResult> GetPublishedTourDetails(long tourId)
    {
        var result = await _getPublishedTourDetailsHandler.Handle(tourId);

        if (!result.Success)
        {
            return NotFound(result.Error);
        }

        return Ok(result.Tour);
    }

    [Authorize(Roles = "Tourist")]
    [HttpPost("{tourId:long}/ratings")]
    public async Task<IActionResult> RateTour(
    long tourId,
    [FromBody] CreateTourRatingRequestDTO request)
    {
        var touristIdClaim =
            User.FindFirst("id")?.Value ??
            User.FindFirst("userId")?.Value ??
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(touristIdClaim))
            return Unauthorized();

        var command = new CreateTourRatingCommand(
            tourId,
            long.Parse(touristIdClaim),
            request.Rating,
            request.Comment);

        var result = await _createTourRatingHandler.Handle(command);

        if (!result.Success)
            return BadRequest(result.Error);

        return Ok();
    }

}