using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Application.Auth.Dtos
{
    public class AuthResponse
    {
        public string Token { get; set; } = null!;

        public DateTime ExpiresAtUtc { get; set; }

        public string Email { get; set; } = null!;

        public string Role { get; set; } = null!;
    }
}
