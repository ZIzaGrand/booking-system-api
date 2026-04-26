using BookingSystem.Application.Bookings.Dots;
using BookingSystem.Application.Rooms.Dtos;
using IntegrationTests.Fixtures;
using IntegrationTests.Helpers;
using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests.Bookings
{
    public sealed class BookingsEndpointsTests : IntegrationTestBase
    {
        public BookingsEndpointsTests(PostgreSqlFixture postgresFixture)
            : base(postgresFixture)
        {
        }

        [Fact]
        public async Task CreateBooking_WithOverlappingRange_ShouldReturnConflict()
        {
            var adminEmail = $"admin_{Guid.NewGuid():N}@example.com";
            var userEmail = $"user_{Guid.NewGuid():N}@example.com";
            const string password = "Password123!";

            await TestAuthHelper.RegisterAsync(Client, adminEmail, password);
            await TestUserHelper.PromoteToAdminAsync(Factory.Services, adminEmail);
            var adminLogin = await TestAuthHelper.LoginAsync(Client, adminEmail, password);

            SetBearerToken(adminLogin.Token);

            var roomResponse = await Client.PostAsJsonAsync("/api/admin/rooms", new CreateRoomRequest
            {
                Name = "Conference Room",
                Description = "Main room",
                Capacity = 10,
                Location = "First floor",
                PricePerHour = 50,
                IsActive = true
            });
            roomResponse.EnsureSuccessStatusCode();

            var room = await roomResponse.Content.ReadFromJsonAsync<RoomResponse>();
            Assert.NotNull(room);

            Client.DefaultRequestHeaders.Authorization = null;

            var userLogin = await TestAuthHelper.RegisterAsync(Client, userEmail, password);
            SetBearerToken(userLogin.Token);

            var start = DateTime.UtcNow.AddDays(1).Date.AddHours(10);
            var end = start.AddHours(2);

            var firstBooking = await Client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest
            {
                RoomId = room!.Id,
                StartAtUtc = start,
                EndAtUtc = end
            });
            firstBooking.EnsureSuccessStatusCode();

            var overlappingBooking = await Client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest
            {
                RoomId = room.Id,
                StartAtUtc = start.AddHours(1),
                EndAtUtc = end.AddHours(1)
            });

            Assert.Equal(HttpStatusCode.BadRequest, overlappingBooking.StatusCode);
        }

        [Fact]
        public async Task GetMyBookings_ShouldReturnCreatedBooking()
        {
            var adminEmail = $"admin_{Guid.NewGuid():N}@example.com";
            var userEmail = $"user_{Guid.NewGuid():N}@example.com";
            const string password = "Password123!";

            await TestAuthHelper.RegisterAsync(Client, adminEmail, password);
            await TestUserHelper.PromoteToAdminAsync(Factory.Services, adminEmail);
            var adminLogin = await TestAuthHelper.LoginAsync(Client, adminEmail, password);

            SetBearerToken(adminLogin.Token);

            var roomResponse = await Client.PostAsJsonAsync("/api/admin/rooms", new CreateRoomRequest
            {
                Name = "Room For Bookings",
                Description = "Room",
                Capacity = 8,
                Location = "Fourth floor",
                PricePerHour = 35,
                IsActive = true
            });
            roomResponse.EnsureSuccessStatusCode();

            var room = await roomResponse.Content.ReadFromJsonAsync<RoomResponse>();
            Assert.NotNull(room);

            Client.DefaultRequestHeaders.Authorization = null;

            var userLogin = await TestAuthHelper.RegisterAsync(Client, userEmail, password);
            SetBearerToken(userLogin.Token);

            var start = DateTime.UtcNow.AddDays(1).Date.AddHours(9);
            var end = start.AddHours(1);

            var createResponse = await Client.PostAsJsonAsync("/api/bookings", new CreateBookingRequest
            {
                RoomId = room!.Id,
                StartAtUtc = start,
                EndAtUtc = end
            });
            createResponse.EnsureSuccessStatusCode();

            var myBookingsResponse = await Client.GetAsync("/api/bookings/my");
            myBookingsResponse.EnsureSuccessStatusCode();

            var bookings = await myBookingsResponse.Content.ReadFromJsonAsync<List<BookingResponse>>();

            Assert.NotNull(bookings);
            Assert.Single(bookings!);
            Assert.Equal(room.Id, bookings[0].RoomId);
            Assert.Equal("Pending", bookings[0].Status);
        }
    }
}
