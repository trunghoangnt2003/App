using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class CryptoDetailPage : ContentPage
{
    private readonly CryptoDetailViewModel _viewModel;

    public CryptoDetailPage(CryptoDetailViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.Cleanup();
    }
}
