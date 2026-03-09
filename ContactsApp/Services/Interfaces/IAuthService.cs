namespace ContactsApp.Services;

public interface IAuthService
{
    Task<bool> SignInWithEmailPasswordAsync(string email, string password);
    Task<bool> RegisterAsync(string email, string password);
    Task SignOutAsync();
    Task<bool> IsAuthenticatedAsync();
    Task<string?> GetUserEmailAsync();
    Task<string?> GetUserNameAsync();
    Task<string?> GetUserPhotoAsync();
    Task<string?> GetAuthTokenAsync();
    Task<string?> GetUserIdAsync();
}

public class UserProfile
{
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PhotoUrl { get; set; } = string.Empty;
    public bool IsAuthenticated { get; set; }
}
