using CommunityToolkit.Mvvm.Messaging;
using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ProfileViewModel viewModel)
        {
            WeakReferenceMessenger.Default.Register<ShakeMessage>(this, (r, m) =>
            {
                MyButton.Shake();
            });
            _ = viewModel.InitializeAsync();
        }

    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        WeakReferenceMessenger.Default.Unregister<ShakeMessage>(this);
    }
}
