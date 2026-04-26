using BookingSystem.Application.Common.Models;
using BookingSystem.Application.Rooms.Dtos;

namespace BookingSystem.Application.Rooms.Interfaces
{
    public interface IRoomService
    {
        Task<RoomResponse> CreateAsync(
            CreateRoomRequest request,
            CancellationToken cancellationToken = default);

        Task<RoomResponse> UpdateAsync(
            Guid id,
            UpdateRoomRequest request,
            CancellationToken cancellationToken = default);

        Task<RoomResponse> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<RoomAvailabilityResponse> CheckAvailabilityAsync(
            Guid roomId,
            CheckRoomAvailabilityQuery query,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<RoomResponse>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<PagedResponse<RoomResponse>> GetPublicAsync(
            GetRoomsQuery query,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            Guid id,
            CancellationToken cancellationToken = default);
    }
}
