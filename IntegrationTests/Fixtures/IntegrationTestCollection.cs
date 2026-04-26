using Xunit;


namespace IntegrationTests.Fixtures
{
    [CollectionDefinition(Name)]
    public sealed class IntegrationTestCollection : ICollectionFixture<PostgreSqlFixture>
    {
        public const string Name = "IntegrationTests";
    }
}
