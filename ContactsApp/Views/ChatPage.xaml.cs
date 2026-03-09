using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class ChatPage : ContentPage
{
    private readonly ChatViewModel _viewModel;

    public ChatPage(ChatViewModel viewModel)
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
