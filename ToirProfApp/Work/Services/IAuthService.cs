namespace Work.Services;

public interface IAuthService
{
    Task<bool> AuthenticateAsync(string email, string password);
    void Logout();
    bool IsAuthenticated { get; }
    long? CurrentUserId { get; }
}
