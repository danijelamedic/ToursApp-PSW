using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToursApp.API.DTOs;
using ToursApp.Tours.Application.Features.ReportTourProblems;
using ToursApp.Tours.Application.Features.Tours.ResolveTourProblems;

namespace ToursApp.API.Controllers.Tours
{
    [ApiController]
    [Route("api/tour-problems")]
    public class TourProblemsController : ControllerBase
    {
        private readonly CreateTourProblemHandler _handler;
        private readonly ResolveTourProblemHandler _resolveHandler;

        public TourProblemsController(CreateTourProblemHandler handler, ResolveTourProblemHandler resolveHandler)
        {
            _handler = handler;
            _resolveHandler = resolveHandler;
        }

        [Authorize(Roles = "Tourist")]
        [HttpPost("tours/{tourId:long}")]
        public async Task<IActionResult> ReportProblem(long tourId,
            [FromBody] CreateTourProblemRequestDTO request)
        {
            var touristIdClaim =
                User.FindFirst("id")?.Value ??
                User.FindFirst("sub")?.Value ??
                User.FindFirst("nameid")?.Value ??
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(touristIdClaim))
                return Unauthorized("User id was not found in token.");

            var touristId = long.Parse(touristIdClaim);

            try
            {
                await _handler.Handle(new CreateTourProblemCommand(
                    tourId,
                    touristId,
                    request.Title,
                    request.Description));

                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Authorize(Roles = "Guide")]
        [HttpPost("{problemId:long}/resolve")]
        public async Task<IActionResult> ResolveProblem(long problemId)
        {
            var guideIdClaim =
                User.FindFirst("id")?.Value ??
                User.FindFirst("sub")?.Value ??
                User.FindFirst("nameid")?.Value ??
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(guideIdClaim))
                return Unauthorized("User id was not found in token.");

            var guideId = long.Parse(guideIdClaim);

            try
            {
                await _resolveHandler.Handle(
                    new ResolveTourProblemCommand(problemId, guideId));

                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }
    }
}
