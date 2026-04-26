using System.ComponentModel.DataAnnotations;

namespace BookingSystem.Application.Bookings.Dots
{
    public class UpdateBookingStatusRequest
    {
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = null!;

    }
}