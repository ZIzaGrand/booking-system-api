using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Application.Bookings.Dots
{
    public class BookingResponse
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public string UserEmail { get; set; } = null!;

        public Guid RoomId { get; set; }

        public string RoomName { get; set; } = null!;

        public DateTime StartAtUtc { get; set; }

        public DateTime EndAtUtc { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = null!;

        public DateTime CreatedAtUtc { get; set; }

        public DateTime? UpdatedAtUtc { get; set; }
    }
}