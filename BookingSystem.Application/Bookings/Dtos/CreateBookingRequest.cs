using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BookingSystem.Application.Bookings.Dots
{
    public class CreateBookingRequest
    {
        [Required]
        public Guid RoomId { get; set; }
        [Required]
        public DateTime StartAtUtc { get; set; }
        [Required]
        public DateTime EndAtUtc { get; set; }

    }
}
