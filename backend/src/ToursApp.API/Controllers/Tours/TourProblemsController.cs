using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToursApp.Tours.Application.Features.ReportTourProblems;
using System.Security.Claims;
using ToursApp.API.DTOs;

namespace ToursApp.API.Controllers.Tours
{
    [Authorize(Roles = "Tourist")]
    [ApiController]
    [Route("api/tour-problems")]
    public class TourProblemsController : ControllerBase
    {
        private readonly CreateTourProblemHandler _handler;

        public TourProblemsController(CreateTourProblemHandler handler)
        {
            _handler = handler;
        }

        [HttpPost("tours/{tourId:long}")]
        public async Task<IActionResult> ReportProblem(
    long tourId,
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
    }
}
