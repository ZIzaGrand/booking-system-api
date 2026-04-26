using BookingSystem.Application.Bookings.Dots;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Application.Bookings.Interfaces
{
    public interface IBookingService
    {
        Task<BookingResponse> CreateAsync(
          Guid userId,
          CreateBookingRequest request,
          CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<BookingResponse>> GetMyAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<BookingResponse>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<BookingResponse> GetByIdAsync(
            Guid bookingId,
            CancellationToken cancellationToken = default);

        Task CancelAsync(
            Guid userId,
            Guid bookingId,
            CancellationToken cancellationToken = default);

        Task<BookingResponse> UpdateStatusAsync(
            Guid bookingId,
            UpdateBookingStatusRequest request,
            CancellationToken cancellationToken = default);
    }
}
