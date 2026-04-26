using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = null!;
    public string PassworHash { get; set; } = null!;
    public UserRole Role { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

