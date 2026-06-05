using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToursApp.API.DTOs;
using ToursApp.Tours.Application.Features.ReportTourProblems;
using ToursApp.Tours.Application.Features.Tours.GetGuideTourProblems;
using ToursApp.Tours.Application.Features.Tours.GetTourProblemStatusHistory;
using ToursApp.Tours.Application.Features.Tours.ResolveTourProblems;
using ToursApp.Tours.Application.Features.Tours.SendTourProblemToReview;

namespace ToursApp.API.Controllers.Tours
{
    [ApiController]
    [Route("api/tour-problems")]
    public class TourProblemsController : ControllerBase
    {
        private readonly CreateTourProblemHandler _createHandler;
        private readonly ResolveTourProblemHandler _resolveHandler;
        private readonly SendTourProblemToReviewHandler _reviewHandler;
        private readonly GetGuideTourProblemsHandler _getGuideTourProblemsHandler;
        private readonly GetTourProblemStatusHistoryHandler _getTourProblemStatusHistoryHandler;

        public TourProblemsController(CreateTourProblemHandler createHandler, 
            ResolveTourProblemHandler resolveHandler,
            SendTourProblemToReviewHandler reviewHandler,
            GetGuideTourProblemsHandler getGuideTourProblemsHandler,
            GetTourProblemStatusHistoryHandler getTourProblemStatusHistoryHandler)
        {
            _createHandler = createHandler;
            _resolveHandler = resolveHandler;
            _reviewHandler = reviewHandler;
            _getGuideTourProblemsHandler = getGuideTourProblemsHandler;
            _getTourProblemStatusHistoryHandler = getTourProblemStatusHistoryHandler;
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
                await _createHandler.Handle(new CreateTourProblemCommand(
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

        [Authorize(Roles = "Guide")]
        [HttpPost("{problemId:long}/send-to-review")]
        public async Task<IActionResult> SendToReview(long problemId)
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
                await _reviewHandler.Handle(
                    new SendTourProblemToReviewCommand(problemId, guideId));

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


        [Authorize(Roles = "Guide")]
        [HttpGet("guide")]
        public async Task<IActionResult> GetGuideProblems()
        {
            var guideIdClaim =
                User.FindFirst("id")?.Value ??
                User.FindFirst("sub")?.Value ??
                User.FindFirst("nameid")?.Value ??
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(guideIdClaim))
                return Unauthorized("User id was not found in token.");

            var guideId = long.Parse(guideIdClaim);

            var result = await _getGuideTourProblemsHandler.Handle(
                new GetGuideTourProblemsCommand(guideId));

            return Ok(result);
        }

        [Authorize]
        [HttpGet("problems/{problemId:long}/status-history")]
        public async Task<IActionResult> GetProblemStatusHistory(long problemId)
        {
            try
            {
                var result = await _getTourProblemStatusHistoryHandler.Handle(
                    new GetTourProblemStatusHistoryCommand(problemId));

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
