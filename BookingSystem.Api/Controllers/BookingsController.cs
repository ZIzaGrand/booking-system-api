using BookingSystem.Application.Bookings.Dots;
using BookingSystem.Application.Bookings.Interfaces;
using BookingSystem.Application.Common.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookingSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(BookingResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<BookingResponse>> Create(
            [FromBody] CreateBookingRequest request,
            CancellationToken cancellationToken)
        {

            var userId = GetCurrentUserId();

            var response = await _bookingService.CreateAsync(userId, request, cancellationToken);

            return CreatedAtAction(
                    nameof(GetMy),
                    null,
                    response);

        }

        [HttpGet("my")]
        [ProducesResponseType(typeof(IReadOnlyCollection<BookingResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IReadOnlyCollection<BookingResponse>>> GetMy(
        CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();

            var response = await _bookingService.GetMyAsync(userId, cancellationToken);
            return Ok(response);
        }

        [HttpPatch("{id:guid}/cancel")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Cancel(
            Guid id,
            CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();

            await _bookingService.CancelAsync(userId, id, cancellationToken);
            return NoContent();
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedException("Invalid user identifier.");
            }

            return userId;
        }
    }
}
