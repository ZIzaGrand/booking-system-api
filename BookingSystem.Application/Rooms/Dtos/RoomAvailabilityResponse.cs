using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Application.Rooms.Dtos
{
    public class RoomAvailabilityResponse
    {
        public Guid RoomId { get; set; }

        public bool IsAvailable { get; set; }

        public DateTime StartAtUtc { get; set; }

        public DateTime EndAtUtc { get; set; }
    }
}
