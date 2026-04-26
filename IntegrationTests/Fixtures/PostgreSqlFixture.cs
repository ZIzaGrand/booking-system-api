using DotNet.Testcontainers.Containers;
using Testcontainers.PostgreSql;
using Xunit;

namespace IntegrationTests.Fixtures
{
    public sealed class PostgreSqlFixture : IAsyncLifetime
    {
        private readonly PostgreSqlContainer _container = new PostgreSqlBuilder()
            .WithImage("postgres:16")
            .WithDatabase("BookingSystemTestDb")
            .WithUsername("bookings_user")
            .WithPassword("bookings_password")
            .Build();

        public string ConnectionString => _container.GetConnectionString();

        public async Task InitializeAsync()
        {
            await _container.StartAsync();
        }

        public async Task DisposeAsync()
        {
            await _container.DisposeAsync();
        }
    }
}
