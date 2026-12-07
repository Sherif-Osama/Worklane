namespace Worklane.IntegrationTest.Infrastructure
{
    public abstract class IntegrationTestBase(WorklaneApiFactory factory) : IAsyncLifetime
    {
        public Task InitializeAsync() => factory.ResetDatabaseAsync();

        public Task DisposeAsync() => Task.CompletedTask;
    }
}
