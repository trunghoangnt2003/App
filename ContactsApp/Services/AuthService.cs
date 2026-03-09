using Microsoft.Extensions.Logging;
using Firebase.Auth;
using Firebase.Auth.Providers;

namespace ContactsApp.Services;

public class AuthService : IAuthService
{
    private readonly ILogger<AuthService>? _logger;
    private static FirebaseAuthClient? _authClient;
    private readonly string _apiKey;
    private readonly string _authDomain;
    public AuthService(IConfigurationService configService,ILogger<AuthService>? logger = null)
    {
        _logger = logger;
        _apiKey = configService.GetFirebaseApiKey();
        _authDomain = configService.GetFirebaseAuthDomain();
        InitializeFirebaseAuth();
    }

    private void InitializeFirebaseAuth()
    {
        if (_authClient == null)
        {
            var config = new FirebaseAuthConfig
            {
                ApiKey = _apiKey,
                AuthDomain = _authDomain,
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                }
            };
            _authClient = new FirebaseAuthClient(config);
        }
    }
 
    public async Task<bool> SignInWithEmailPasswordAsync(string email, string password)
    {
        try
        {
            _logger?.LogInformation("Starting Email/Password Sign In");

            var userCredential = await _authClient!.SignInWithEmailAndPasswordAsync(email, password);

            if (userCredential?.User != null)
            {
                await SaveUserInfoAsync(userCredential.User);
                _logger?.LogInformation("User signed in: {Email}", email);
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during sign in");
            throw; // Let ViewModel handle the error
        }
    }

    public async Task<bool> RegisterAsync(string email, string password)
    {
        try
        {
            _logger?.LogInformation("Creating new account for: {Email}", email);

            var userCredential = await _authClient!.CreateUserWithEmailAndPasswordAsync(email, password);

            if (userCredential?.User != null)
            {
                await SaveUserInfoAsync(userCredential.User);
                _logger?.LogInformation("Account created successfully: {Email}", email);
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during registration");
            throw; // Let ViewModel handle the error
        }
    }

    private async Task SaveUserInfoAsync(User user)
    {
        Preferences.Set("IsAuthenticated", true);
        Preferences.Set("UserEmail", user.Info?.Email ?? string.Empty);
        Preferences.Set("UserName", user.Info?.Email?.Split('@')[0] ?? "User");
        Preferences.Set("UserPhoto", user.Info?.PhotoUrl ?? string.Empty);
        Preferences.Set("UserId", user.Uid ?? string.Empty);
        await Task.CompletedTask;
    }

    public async Task SignOutAsync()
    {
        try
        {
            _logger?.LogInformation("Signing out");

            _authClient?.SignOut();

            // Clear preferences
            Preferences.Remove("IsAuthenticated");
            Preferences.Remove("UserEmail");
            Preferences.Remove("UserName");
            Preferences.Remove("UserPhoto");
            Preferences.Remove("UserId");

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during sign out");
        }
    }

    public Task<bool> IsAuthenticatedAsync()
    {
        var isAuth = _authClient?.User != null;
        return Task.FromResult(isAuth);
    }

    public Task<string?> GetUserEmailAsync()
    {
        var email = _authClient?.User?.Info?.Email 
            ?? Preferences.Get("UserEmail", string.Empty);
        return Task.FromResult<string?>(email);
    }

    public Task<string?> GetUserNameAsync()
    {
        var name = _authClient?.User?.Info?.DisplayName 
            ?? Preferences.Get("UserName", string.Empty);
        return Task.FromResult<string?>(name);
    }

    public Task<string?> GetUserPhotoAsync()
    {
        var photo = _authClient?.User?.Info?.PhotoUrl 
            ?? Preferences.Get("UserPhoto", string.Empty);
        return Task.FromResult<string?>(photo);
    }

    public Task<string?> GetUserIdAsync()
    {
        var userId = _authClient?.User?.Uid ?? Preferences.Get("UserId", string.Empty);
        return Task.FromResult<string?>(userId);
    }
    public async Task<string?> GetAuthTokenAsync()
    {
        try
        {
            var user = _authClient?.User;
            if (user?.Credential != null)
            {
                // Lấy ID Token từ Firebase Auth
                var token =  user.Credential.IdToken;
                _logger?.LogInformation("Auth token retrieved successfully");
                return token;
            }

            _logger?.LogWarning("No authenticated user or credential found");
            return null;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting auth token");
            return null;
        }
    }
}
