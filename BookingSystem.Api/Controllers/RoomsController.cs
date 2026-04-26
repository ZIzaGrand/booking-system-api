using BookingSystem.Application.Common.Models;
using BookingSystem.Application.Rooms.Dtos;
using BookingSystem.Application.Rooms.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyCollection<RoomResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyCollection<RoomResponse>>> GetPublic(
            [FromQuery] GetRoomsQuery query,
            CancellationToken cancellationToken)
        {
            var response = await _roomService.GetPublicAsync(query, cancellationToken);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("{id:guid}/availability")]
        [ProducesResponseType(typeof(RoomAvailabilityResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RoomAvailabilityResponse>> CheckAvailability(
            Guid id,
            [FromQuery] CheckRoomAvailabilityQuery query,
            CancellationToken cancellationToken)
        {
            var response = await _roomService.CheckAvailabilityAsync(id, query, cancellationToken);
            return Ok(response);
        }
    }
}