using BookingSystem.Application.Bookings.Dots;
using BookingSystem.Application.Bookings.Interfaces;
using BookingSystem.Application.Common.Exceptions;
using BookingSystem.Application.Common.Interfaces;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;


namespace BookingSystem.Application.Bookings.Services
{
    public class BookingService : IBookingService
    {
        private readonly IAppDbContext _dbContext;

        public BookingService(IAppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BookingResponse> CreateAsync(
            Guid userId,
            CreateBookingRequest request,
            CancellationToken cancellationToken = default)
        {

            ValidateBookingDates(request.StartAtUtc, request.EndAtUtc);

            var user = await _dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
            var room = await _dbContext.Rooms
                .FirstOrDefaultAsync(x => x.Id == request.RoomId, cancellationToken);

            if (user is null)
            {
                throw new NotFoundException("User was not found.");
            }

            if (room is null)
            {
                throw new NotFoundException("Room was not found.");
            }

            if (!room.IsActive)
            {
                throw new BadRequestException("Room is not active.");
            }

            // имеются наложения в бронировании для данной комнаты и указанного диапазона дат
            var HasOverlap = await _dbContext.Bookings.AnyAsync(
                x => x.RoomId == request.RoomId
                && x.Status != BookingStatus.Cancelled
                && x.EndAtUtc > request.StartAtUtc,
                cancellationToken);

            if (HasOverlap)
            {
                throw new BadRequestException("The room is already booked for the specified time range.");
            }

            var durationInHours = (decimal)(request.EndAtUtc - request.StartAtUtc).TotalHours;
            var totalPrice = Math.Round(durationInHours * room.PricePerHour, 2, MidpointRounding.AwayFromZero);

            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                RoomId = room.Id,
                StartAtUtc = request.StartAtUtc,
                EndAtUtc = request.EndAtUtc,
                TotalPrice = totalPrice,
                Status = BookingStatus.Pending,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.Bookings.Add(booking);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new BookingResponse
            {
                Id = booking.Id,
                UserId = user.Id,
                UserEmail = user.Email,
                RoomId = room.Id,
                RoomName = room.Name,
                StartAtUtc = booking.StartAtUtc,
                EndAtUtc = booking.EndAtUtc,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status.ToString(),
                CreatedAtUtc = booking.CreatedAtUtc,
                UpdatedAtUtc = booking.UpdatedAtUtc
            };
        }
        public async Task<IReadOnlyCollection<BookingResponse>> GetMyAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            var bookings = await _dbContext.Bookings
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new BookingResponse
            {
                Id = x.Id,
                UserId = x.UserId,
                UserEmail = x.User.Email,
                RoomId = x.RoomId,
                RoomName = x.Room.Name,
                StartAtUtc = x.StartAtUtc,
                EndAtUtc = x.EndAtUtc,
                TotalPrice = x.TotalPrice,
                Status = x.Status.ToString(),
                CreatedAtUtc = x.CreatedAtUtc,
                UpdatedAtUtc = x.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);

            return bookings;
        }
        public async Task<IReadOnlyCollection<BookingResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
        {
            var bookings = await _dbContext.Bookings
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(x => new BookingResponse
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    UserEmail = x.User.Email,
                    RoomId = x.RoomId,
                    RoomName = x.Room.Name,
                    StartAtUtc = x.StartAtUtc,
                    EndAtUtc = x.EndAtUtc,
                    TotalPrice = x.TotalPrice,
                    Status = x.Status.ToString(),
                    CreatedAtUtc = x.CreatedAtUtc,
                    UpdatedAtUtc = x.UpdatedAtUtc
                })
                .ToListAsync(cancellationToken);

            return bookings;
        }

        public async Task<BookingResponse> GetByIdAsync(
            Guid bookingId,
            CancellationToken cancellationToken = default)
        {
            var booking = await _dbContext.Bookings
                .AsNoTracking()
                .Where(x => x.Id == bookingId)
                .Select(x => new BookingResponse
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    UserEmail = x.User.Email,
                    RoomId = x.RoomId,
                    RoomName = x.Room.Name,
                    StartAtUtc = x.StartAtUtc,
                    EndAtUtc = x.EndAtUtc,
                    TotalPrice = x.TotalPrice,
                    Status = x.Status.ToString(),
                    CreatedAtUtc = x.CreatedAtUtc,
                    UpdatedAtUtc = x.UpdatedAtUtc
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (booking is null)
            {
                throw new NotFoundException("Booking was not found.");
            }

            return booking;
        }

        public async Task CancelAsync(
            Guid userId,
            Guid bookingId,
            CancellationToken cancellationToken = default)
        {
            var booking = await _dbContext.Bookings
                .FirstOrDefaultAsync(x => x.Id == bookingId, cancellationToken);

            if (booking is null)
            {
                throw new NotFoundException("Booking was not found.");
            }

            if (booking.UserId != userId)
            {
                throw new UnauthorizedException("You can cancel only your own bookings.");
            }

            if (booking.Status == BookingStatus.Cancelled)
            {
                throw new BadRequestException("Booking is already cancelled.");
            }

            if (booking.Status == BookingStatus.Completed)
            {
                throw new BadRequestException("Completed booking cannot be cancelled.");
            }

            booking.Status = BookingStatus.Cancelled;
            booking.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<BookingResponse> UpdateStatusAsync(
            Guid bookingId,
            UpdateBookingStatusRequest request,
            CancellationToken cancellationToken = default)
        {
            var booking = await _dbContext.Bookings
                .Include(x => x.User)
                .Include(x => x.Room)
                .FirstOrDefaultAsync(x => x.Id == bookingId, cancellationToken);

            if (booking is null)
            {
                throw new NotFoundException("Booking was not found.");
            }

            if (!Enum.TryParse<BookingStatus>(request.Status, true, out var parsedStatus))
            {
                throw new BadRequestException("Invalid booking status.");
            }

            booking.Status = parsedStatus;
            booking.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new BookingResponse
            {
                Id = booking.Id,
                UserId = booking.UserId,
                UserEmail = booking.User.Email,
                RoomId = booking.RoomId,
                RoomName = booking.Room.Name,
                StartAtUtc = booking.StartAtUtc,
                EndAtUtc = booking.EndAtUtc,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status.ToString(),
                CreatedAtUtc = booking.CreatedAtUtc,
                UpdatedAtUtc = booking.UpdatedAtUtc
            };
        }

        private static void ValidateBookingDates(DateTime startAtUtc, DateTime endAtUtc)
        {
            if (startAtUtc >= endAtUtc)
            {
                throw new BadRequestException("StartAtUtc must be earlier than EndAtUtc.");
            }

            if (startAtUtc <= DateTime.UtcNow)
            {
                throw new BadRequestException("Booking start time must be in the future.");
            }
        }
    }
}
