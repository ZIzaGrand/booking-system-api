using BookingSystem.Application.Auth.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Application.Auth.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(
            RegisterRequest request,
            CancellationToken cancellationToken = default);

        Task<AuthResponse> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken = default);
    }
}
