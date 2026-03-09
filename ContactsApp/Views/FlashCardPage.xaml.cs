using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class FlashCardPage : ContentPage
{
    private readonly FlashCardViewModel _viewModel;

    public FlashCardPage(FlashCardViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Fire and forget để trang hiển thị ngay
        _ = _viewModel.InitializeAsync();
    }
}
