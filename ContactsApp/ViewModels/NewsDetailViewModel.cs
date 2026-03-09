using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Models;
using Microsoft.Extensions.Logging;

namespace ContactsApp.ViewModels;

[QueryProperty(nameof(Article), "Article")]
public partial class NewsDetailViewModel : BaseViewModel
{
    private readonly ILogger<NewsDetailViewModel>? _logger;

    [ObservableProperty]
    private NewsArticleDto? article;

    public NewsDetailViewModel(ILogger<NewsDetailViewModel>? logger = null)
    {
        _logger = logger;
    }

    [RelayCommand]
    private async Task OpenInBrowserAsync()
    {
        if (Article == null || string.IsNullOrEmpty(Article.Url))
            return;

        try
        {
            await Browser.OpenAsync(Article.Url, BrowserLaunchMode.SystemPreferred);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", "Failed to open article in browser", "OK");
        }
    }

    [RelayCommand]
    private async Task ShareArticleAsync()
    {
        if (Article == null || string.IsNullOrEmpty(Article.Url))
            return;

        try
        {
            await Share.RequestAsync(new ShareTextRequest
            {
                Title = Article.Title,
                Text = Article.Description,
                Uri = Article.Url
            });
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error sharing article");
        }
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
