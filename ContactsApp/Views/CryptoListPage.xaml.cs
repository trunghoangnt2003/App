using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class CryptoListPage : ContentPage
{
    private readonly CryptoListViewModel _viewModel;

    public CryptoListPage(CryptoListViewModel viewModel)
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
