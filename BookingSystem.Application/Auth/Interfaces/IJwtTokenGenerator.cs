using BookingSystem.Application.Auth.Dtos;
using BookingSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Application.Auth.Interfaces
{
    public interface IJwtTokenGenerator
    {
        AuthResponse GenerateToken(User user);
    }
}
