using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Application.Auth.Dtos
{
    public class CurrentUserResponse
    {
        public string UserId { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
    }
}
