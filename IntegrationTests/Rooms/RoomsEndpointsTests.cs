using BookingSystem.Application.Rooms.Dtos;
using IntegrationTests.Fixtures;
using IntegrationTests.Helpers;
using System.Net.Http.Json;
using System.Net;

namespace IntegrationTests.Rooms
{
    public sealed class RoomsEndpointsTests : IntegrationTestBase
    {
        public RoomsEndpointsTests(PostgreSqlFixture postgresFixture)
            : base(postgresFixture)
        {
        }

        [Fact]
        public async Task PublicRooms_ShouldReturnOnlyActiveRooms()
        {
            var adminEmail = $"admin_{Guid.NewGuid():N}@example.com";
            const string password = "AdminPassword123!";

            await TestAuthHelper.RegisterAsync(Client, adminEmail, password);
            await TestUserHelper.PromoteToAdminAsync(Factory.Services, adminEmail);

            var adminLogin = await TestAuthHelper.LoginAsync(Client, adminEmail, password);
            SetBearerToken(adminLogin.Token);

            var activeResponse = await Client.PostAsJsonAsync("/api/admin/rooms", new CreateRoomRequest
            {
                Name = "Active Room",
                Description = "Active room",
                Capacity = 10,
                Location = "First floor",
                PricePerHour = 25,
                IsActive = true
            });
            activeResponse.EnsureSuccessStatusCode();

            var inactiveResponse = await Client.PostAsJsonAsync("/api/admin/rooms", new CreateRoomRequest
            {
                Name = "Inactive Room",
                Description = "Inactive room",
                Capacity = 8,
                Location = "Second floor",
                PricePerHour = 20,
                IsActive = false
            });
            inactiveResponse.EnsureSuccessStatusCode();

            Client.DefaultRequestHeaders.Authorization = null;

            var publicResponse = await Client.GetAsync("/api/rooms");
            publicResponse.EnsureSuccessStatusCode();

            var payload = await publicResponse.Content.ReadFromJsonAsync<BookingSystem.Application.Common.Models.PagedResponse<RoomResponse>>();

            Assert.NotNull(payload);
            Assert.Single(payload!.Items);
            Assert.Equal("Active Room", payload.Items.First().Name);
        }

        [Fact]
        public async Task AdminRooms_WithoutAdminRole_ShouldReturnForbidden()
        {
            var userEmail = $"user_{Guid.NewGuid():N}@example.com";
            const string password = "UserPassword123!";

            var user = await TestAuthHelper.RegisterAsync(Client, userEmail, password);
            SetBearerToken(user.Token);

            var response = await Client.PostAsJsonAsync("/api/admin/rooms", new CreateRoomRequest
            {
                Name = "Forbidden Room",
                Description = "No access",
                Capacity = 6,
                Location = "Third floor",
                PricePerHour = 30
            });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }
}
