namespace ContactsApp;

public static class FirebaseExtensions
{
    public static MauiAppBuilder RegisterFirebaseServices(this MauiAppBuilder builder)
    {
        // FirebaseAuthentication.net doesn't require platform-specific initialization
        // Configuration is done in AuthService constructor
        return builder;
    }
}
