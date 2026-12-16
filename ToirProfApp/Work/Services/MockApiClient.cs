namespace Work.Services;

public sealed class MockApiClient : IApiClient
{
    public Task<T> GetAsync<T>(string endpoint)
        => Task.FromResult(Activator.CreateInstance<T>());
}
