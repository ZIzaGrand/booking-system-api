using System;
using System.Collections.Generic;
using System.Text;
using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Entities;

public class Booking
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid RoomId { get; set; }

    public DateTime StartAtUtc { get; set; }

    public DateTime EndAtUtc { get; set; }

    public decimal TotalPrice { get; set; }

    public BookingStatus Status { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public User User { get; set; } = null!;

    public Room Room { get; set; } = null!;
}