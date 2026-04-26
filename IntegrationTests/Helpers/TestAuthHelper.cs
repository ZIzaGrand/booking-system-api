using System.Net.Http.Json;
using BookingSystem.Application.Auth.Dtos;

namespace IntegrationTests.Helpers
{
    public static class TestAuthHelper
    {
        public static async Task<AuthResponse> RegisterAsync(
            HttpClient client,
            string email,
            string password)
        {
            var response = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
            {
                Email = email,
                Password = password
            });

            response.EnsureSuccessStatusCode();

            var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
            Assert.NotNull(authResponse);

            return authResponse!;
        }

        public static async Task<AuthResponse> LoginAsync(
            HttpClient client,
            string email,
            string password)
        {
            var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                Email = email,
                Password = password
            });

            response.EnsureSuccessStatusCode();

            var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
            Assert.NotNull(authResponse);

            return authResponse!;
        }
    }
}
