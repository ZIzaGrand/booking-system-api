using System.Net;
using System.Net.Http.Json;
using BookingSystem.Application.Auth.Dtos;
using IntegrationTests.Fixtures;


namespace IntegrationTests.Auth
{
    public sealed class AuthEndpointsTests : IntegrationTestBase
    {
        public AuthEndpointsTests(PostgreSqlFixture postgresFixture)
            : base(postgresFixture)
        {
        }

        [Fact]
        public async Task Register_ShouldReturnToken()
        {
            var email = $"user_{Guid.NewGuid():N}@example.com";

            var response = await Client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
            {
                Email = email,
                Password = "TestPassword123!"
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var payload = await response.Content.ReadFromJsonAsync<AuthResponse>();

            Assert.NotNull(payload);
            Assert.False(string.IsNullOrWhiteSpace(payload!.Token));
            Assert.Equal(email.ToLowerInvariant(), payload.Email);
            Assert.Equal("User", payload.Role);
        }

        [Fact]
        public async Task Register_WithDuplicateEmail_ShouldReturnConflict()
        {
            var email = $"dup_{Guid.NewGuid():N}@example.com";

            await Client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
            {
                Email = email,
                Password = "TestPassword123!"
            });

            var secondResponse = await Client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
            {
                Email = email,
                Password = "TestPassword123!"
            });

            Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
        }

        [Fact]
        public async Task Login_WithWrongPassword_ShouldReturnUnauthorized()
        {
            var email = $"login_{Guid.NewGuid():N}@example.com";

            await Client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
            {
                Email = email,
                Password = "CorrectPassword123!"
            });

            var loginResponse = await Client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                Email = email,
                Password = "WrongPassword123!"
            });

            Assert.Equal(HttpStatusCode.Unauthorized, loginResponse.StatusCode);
        }
    }
}
