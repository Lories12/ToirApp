namespace Work.Services;

public interface IApiClient
{
    Task<T> GetAsync<T>(string endpoint);
}
