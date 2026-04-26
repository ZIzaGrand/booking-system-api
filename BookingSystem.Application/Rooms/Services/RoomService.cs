using BookingSystem.Application.Common.Exceptions;
using BookingSystem.Application.Common.Interfaces;
using BookingSystem.Application.Common.Models;
using BookingSystem.Application.Rooms.Dtos;
using BookingSystem.Application.Rooms.Interfaces;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;


namespace BookingSystem.Application.Rooms.Services
{
    public class RoomService : IRoomService
    {
        private readonly IAppDbContext _dbContext;

        public RoomService(IAppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<RoomResponse> CreateAsync(
            CreateRoomRequest request,
            CancellationToken cancellationToken = default)
        {
            var room = new Room
            {
                Id = Guid.NewGuid(),
                Name = request.Name.Trim(),
                Description = request.Description.Trim(),
                Capacity = request.Capacity,
                Location = request.Location.Trim(),
                PricePerHour = request.PricePerHour,
                IsActive = request.IsActive,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.Rooms.Add(room);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return MapToResponse(room);
        }

        public async Task<RoomResponse> UpdateAsync(
            Guid id,
            UpdateRoomRequest request,
            CancellationToken cancellationToken = default)
        {
            var room = await _dbContext.Rooms
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (room is null)
            {
                throw new NotFoundException("Room was not found.");
            }

            room.Name = request.Name.Trim();
            room.Description = request.Description.Trim();
            room.Capacity = request.Capacity;
            room.Location = request.Location.Trim();
            room.PricePerHour = request.PricePerHour;
            room.IsActive = request.IsActive;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return MapToResponse(room);
        }

        public async Task<RoomResponse> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var room = await _dbContext.Rooms
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (room is null)
            {
                throw new NotFoundException("Room was not found.");
            }

            return MapToResponse(room);
        }

        public async Task<IReadOnlyCollection<RoomResponse>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var rooms = await _dbContext.Rooms
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(x => new RoomResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    Capacity = x.Capacity,
                    Location = x.Location,
                    PricePerHour = x.PricePerHour,
                    IsActive = x.IsActive,
                    CreatedAtUtc = x.CreatedAtUtc
                })
                .ToListAsync(cancellationToken);

            return rooms;
        }

        public async Task<PagedResponse<RoomResponse>> GetPublicAsync(
            GetRoomsQuery query,
            CancellationToken cancellationToken = default)
        {
            var roomsQuery = _dbContext.Rooms
                .AsNoTracking()
                .Where(x => x.IsActive)
                .AsQueryable();



            if (!string.IsNullOrWhiteSpace(query.Location))
            {
                var location = query.Location.Trim().ToLower();
                roomsQuery = roomsQuery.Where(x => x.Location.ToLower().Contains(location));
            }

            if (query.MinCapacity.HasValue)
            {
                roomsQuery = roomsQuery.Where(x => x.Capacity >= query.MinCapacity.Value);
            }

            if (query.MinPrice.HasValue)
            {
                roomsQuery = roomsQuery.Where(x => x.PricePerHour >= query.MinPrice.Value);
            }

            if (query.MaxPrice.HasValue)
            {
                roomsQuery = roomsQuery.Where(x => x.PricePerHour <= query.MaxPrice.Value);
            }

            roomsQuery = ApplySorting(roomsQuery, query.SortBy, query.SortOrder);

            var totalCount = await roomsQuery.CountAsync(cancellationToken);

            var items = await roomsQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(x => new RoomResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    Capacity = x.Capacity,
                    Location = x.Location,
                    PricePerHour = x.PricePerHour,
                    IsActive = x.IsActive,
                    CreatedAtUtc = x.CreatedAtUtc
                })
                .ToListAsync(cancellationToken);

            return new PagedResponse<RoomResponse>
            {
                Items = items,
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize)
            };
        }

        public async Task<RoomAvailabilityResponse> CheckAvailabilityAsync(
            Guid roomId,
            CheckRoomAvailabilityQuery query,
            CancellationToken cancellationToken = default)
        {
            ValidateAvailabilityDates(query.StartAtUtc, query.EndAtUtc);

            var room = await _dbContext.Rooms
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == roomId, cancellationToken);

            if (room is null)
            {
                throw new NotFoundException("Room was not found.");
            }

            if (!room.IsActive)
            {
                return new RoomAvailabilityResponse
                {
                    RoomId = roomId,
                    IsAvailable = false,
                    StartAtUtc = query.StartAtUtc,
                    EndAtUtc = query.EndAtUtc
                };
            }

            var hasOverlap = await _dbContext.Bookings.AnyAsync(
                x => x.RoomId == roomId
                     && (x.Status == BookingStatus.Pending || x.Status == BookingStatus.Confirmed)
                     && x.StartAtUtc < query.EndAtUtc
                     && query.StartAtUtc < x.EndAtUtc,
                cancellationToken);

            return new RoomAvailabilityResponse
            {
                RoomId = roomId,
                IsAvailable = !hasOverlap,
                StartAtUtc = query.StartAtUtc,
                EndAtUtc = query.EndAtUtc
            };
        }

        public async Task DeleteAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var room = await _dbContext.Rooms
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (room is null)
            {
                throw new NotFoundException("Room was not found.");
            }

            room.IsActive = false;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        private static RoomResponse MapToResponse(Room room)
        {
            return new RoomResponse
            {
                Id = room.Id,
                Name = room.Name,
                Description = room.Description,
                Capacity = room.Capacity,
                Location = room.Location,
                PricePerHour = room.PricePerHour,
                IsActive = room.IsActive,
                CreatedAtUtc = room.CreatedAtUtc
            };
        }
        private static IQueryable<Room> ApplySorting(
            IQueryable<Room> query,
            string? sortBy,
            string? sortOrder)
        {
            var normalizedSortBy = sortBy?.Trim().ToLowerInvariant();
            var normalizedSortOrder = sortOrder?.Trim().ToLowerInvariant();

            var isDescending = normalizedSortOrder != "asc";

            return normalizedSortBy switch
            {
                "price" => isDescending
                    ? query.OrderByDescending(x => x.PricePerHour)
                    : query.OrderBy(x => x.PricePerHour),

                "capacity" => isDescending
                    ? query.OrderByDescending(x => x.Capacity)
                    : query.OrderBy(x => x.Capacity),

                "name" => isDescending
                    ? query.OrderByDescending(x => x.Name)
                    : query.OrderBy(x => x.Name),

                _ => isDescending
                    ? query.OrderByDescending(x => x.CreatedAtUtc)
                    : query.OrderBy(x => x.CreatedAtUtc)
            };
        }

        private static void ValidateAvailabilityDates(DateTime startAtUtc, DateTime endAtUtc)
        {
            if (startAtUtc >= endAtUtc)
            {
                throw new BadRequestException("StartAtUtc must be earlier than EndAtUtc.");
            }

            if (startAtUtc <= DateTime.UtcNow)
            {
                throw new BadRequestException("Availability check start time must be in the future.");
            }
        }
    }
}