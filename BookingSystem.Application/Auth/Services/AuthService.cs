using BookingSystem.Application.Auth.Dtos;
using BookingSystem.Application.Auth.Interfaces;
using BookingSystem.Application.Common.Interfaces;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BookingSystem.Application.Common.Exceptions;

namespace BookingSystem.Application.Auth.Services
{

    public class AuthService : IAuthService
    {
        private readonly IAppDbContext _dbContext;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(
            IAppDbContext dbContext,
            IPasswordHasher<User> passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _dbContext = dbContext;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResponse> RegisterAsync(
            RegisterRequest request,
            CancellationToken cancellationToken = default)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var existingUser = await _dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);

            if (existingUser is not null)
            {
                throw new ConflictException("User with this email already exists.");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = normalizedEmail,
                Role = UserRole.User,
                CreatedAtUtc = DateTime.UtcNow
            };
            // todo: переименовать PassworHash в PasswordHash
            user.PassworHash = _passwordHasher.HashPassword(user, request.Password);

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return _jwtTokenGenerator.GenerateToken(user);
        }

        public async Task<AuthResponse> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken = default)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var user = await _dbContext.Users
                .FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);

            if (user is null)
            {
                throw new UnauthorizedException("Invalid email or password.");
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PassworHash,
                request.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedException("Invalid email or password.");
            }

            return _jwtTokenGenerator.GenerateToken(user);
        }
    }
}