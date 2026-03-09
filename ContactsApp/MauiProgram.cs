using ContactsApp.Repositories;
using ContactsApp.Services;
using ContactsApp.ViewModels;
using ContactsApp.Views;
using MauiIcons.Material;
﻿using Microsoft.Extensions.Logging;
using Syncfusion.Licensing;
using Syncfusion.Maui.Core.Hosting;
using ContactsApp.Controls;

using ContactsApp.PlatformHandlers;


#if ANDROID
using ContactsApp.Platforms.Android.Services;
#elif IOS
using ContactsApp.Platforms.iOS.Services;
#endif

namespace ContactsApp;

public static class MauiProgram
{

    public static MauiApp CreateMauiApp()
    {
        SyncfusionLicenseProvider.RegisterLicense("33322e302e303b33323boV+KSX/rUSUUOgN6ia2EPOr/RRQ8jMFdo4s/ztOC7KU=");
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureSyncfusionCore()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            })
            .UseMaterialMauiIcons() 
            .RegisterFirebaseServices();
        builder.ConfigureMauiHandlers(handlers =>
        {
            handlers.AddHandler(typeof(CustomButton), typeof(CustomButtonHandler));
        });
        // Register Realm Database Service (Dependency Injection)
        builder.Services.AddSingleton<IRealmDatabase, RealmDatabase>();

        // Register Repositories
        builder.Services.AddSingleton<IContactRepository, ContactRepository>();
        builder.Services.AddSingleton<IReminderRepository, ReminderRepository>();
        builder.Services.AddSingleton<IWeatherRepository, WeatherRepository>();
        builder.Services.AddSingleton<INewsRepository, NewsRepository>();
        builder.Services.AddSingleton<IFlashCardRepository, FlashCardRepository>();

        // Register Services
        builder.Services.AddSingleton<IConfigurationService, ConfigurationService>();
        builder.Services.AddSingleton<IContactService, ContactService>();
        builder.Services.AddSingleton<IImageService, ImageService>();
        builder.Services.AddSingleton<IAuthService, AuthService>();
        builder.Services.AddSingleton<ICloudSyncService, FirebaseCloudSyncService>();

        // Register platform-specific Notification Service
#if ANDROID
        builder.Services.AddSingleton<INotificationService, Platforms.Android.Services.AndroidNotificationService>();
#elif IOS
        builder.Services.AddSingleton<INotificationService, Platforms.iOS.Services.iOSNotificationService>();
#endif

        builder.Services.AddSingleton<IReminderService, ReminderService>();
        builder.Services.AddSingleton<DataSeederService>();
        builder.Services.AddSingleton<IWeatherService, WeatherService>();
        builder.Services.AddSingleton<IChatService, ChatService>();
        builder.Services.AddSingleton<INewsService, NewsService>();
        builder.Services.AddSingleton<IDictionaryApiService, DictionaryApiService>();
        builder.Services.AddSingleton<IFlashCardService, FlashCardService>();
        builder.Services.AddSingleton<ICryptoService, CryptoService>();
        builder.Services.AddSingleton<ISudokuService, SudokuService>();
        // Register ViewModels
        builder.Services.AddSingleton<ContactListViewModel>();
        builder.Services.AddSingleton<ContactDetailViewModel>();
        builder.Services.AddSingleton<ContactEditViewModel>();
        builder.Services.AddTransient<ReminderEditViewModel>();
        builder.Services.AddSingleton<ReminderListViewModel>();
        builder.Services.AddSingleton<WeatherViewModel>();
        builder.Services.AddSingleton<ProfileViewModel>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<ChatViewModel>();
        builder.Services.AddSingleton<NewsListViewModel>();
        builder.Services.AddTransient<NewsDetailViewModel>();
        builder.Services.AddSingleton<FlashCardViewModel>();
        builder.Services.AddSingleton<UtilitiesViewModel>();
        builder.Services.AddSingleton<CryptoListViewModel>();
        builder.Services.AddTransient<CryptoDetailViewModel>();
        builder.Services.AddTransient<SudokuGameViewModel>();

        // Register Pages
        builder.Services.AddSingleton<ContactListPage>();
        builder.Services.AddSingleton<ContactDetailPage>();
        builder.Services.AddSingleton<ContactEditPage>();
        builder.Services.AddTransient<ReminderEditPage>();
        builder.Services.AddSingleton<ReminderListPage>();
        builder.Services.AddSingleton<WeatherPage>();
        builder.Services.AddSingleton<ProfilePage>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<ChatPage>();
        builder.Services.AddSingleton<NewsListPage>();
        builder.Services.AddTransient<NewsDetailPage>();
        builder.Services.AddSingleton<FlashCardPage>();
        builder.Services.AddSingleton<UtilitiesPage>();
        builder.Services.AddSingleton<CryptoListPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}

