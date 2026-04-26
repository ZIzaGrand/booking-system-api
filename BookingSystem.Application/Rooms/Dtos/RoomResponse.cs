using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Application.Rooms.Dtos
{
    public class RoomResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int Capacity { get; set; }

        public string Location { get; set; } = null!;

        public decimal PricePerHour { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAtUtc { get; set; }
    }
}
