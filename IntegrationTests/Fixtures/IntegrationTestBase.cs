using BookingSystem.IntegrationTests.Fixtures;
using System.Net.Http.Headers;

namespace IntegrationTests.Fixtures
{
    [Collection(IntegrationTestCollection.Name)]
    public abstract class IntegrationTestBase : IAsyncLifetime
    {
        private readonly PostgreSqlFixture _postgresFixture;
        protected CustomWebApplicationFactory Factory = null!;
        protected HttpClient Client = null!;

        protected IntegrationTestBase(PostgreSqlFixture postgresFixture)
        {
            _postgresFixture = postgresFixture;
        }

        public virtual Task InitializeAsync()
        {
            Factory = new CustomWebApplicationFactory(_postgresFixture.ConnectionString);
            Client = Factory.CreateClient();
            return Task.CompletedTask;
        }

        public virtual async Task DisposeAsync()
        {
            Client.Dispose();
            await Factory.DisposeAsync();
        }

        protected void SetBearerToken(string token)
        {
            Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
