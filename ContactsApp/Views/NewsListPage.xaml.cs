using ContactsApp.ViewModels;
using Microsoft.Extensions.Logging;

namespace ContactsApp.Views;

public partial class NewsListPage : ContentPage
{
    private readonly NewsListViewModel _viewModel;
    private readonly ILogger<NewsListPage>? _logger;

    public NewsListPage(NewsListViewModel viewModel, ILogger<NewsListPage>? logger = null)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _logger = logger;
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        try
        {
            base.OnAppearing();
            // Fire and forget để trang hiển thị ngay
            _ = _viewModel.InitializeAsync();
        }
        catch (Exception ex)
        {
            _ = DisplayAlertAsync("Error", $"An error occurred while loading news: {ex.Message}", "OK");
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Cleanup và đảm bảo IsRefreshing = false
        if (_viewModel != null)
        {
            _viewModel.IsRefreshing = false;
            _logger?.LogInformation("NewsListPage disappearing, IsRefreshing force set to false")
                
                
                
                
                ;
        }
    }
}
