using ContactsApp.ViewModels;

namespace ContactsApp.Views;

public partial class NewsDetailPage : ContentPage
{
    private readonly NewsDetailViewModel _viewModel;

    public NewsDetailPage(NewsDetailViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }
}
