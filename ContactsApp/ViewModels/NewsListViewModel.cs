using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Models;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;

namespace ContactsApp.ViewModels;

public partial class NewsListViewModel : BaseViewModel
{
    private readonly INewsService _newsService;
    private readonly ILogger<NewsListViewModel>? _logger;

    [ObservableProperty]
    private bool isLoadingNews = false;

    [ObservableProperty]
    private bool isRefreshing = false;

    [ObservableProperty]
    private bool isLoadingMore = false;

    [ObservableProperty]
    private bool canLoadMore = true;

    private int _currentPage = 1;
    private const int PageSize = 20;
    private readonly string[] _categories = { "general", "technology", "business", "entertainment", "health", "science", "sports" };
    private int _categoryIndex = 0;

    public ObservableCollection<NewsArticleDto> Articles { get; } = new();

    public NewsListViewModel(INewsService newsService, ILogger<NewsListViewModel>? logger = null)
    {
        _newsService = newsService ?? throw new ArgumentNullException(nameof(newsService));
        _logger = logger;
    }

    public override async Task InitializeAsync()
    {
        if (Articles.Count == 0)
        {
            _ = LoadNewsAsync();
        }
    }

    [RelayCommand]
    private async Task LoadNewsAsync()
    {
        if (IsLoadingNews || IsRefreshing)
            return;

        try
        {
            if (Articles.Count == 0)
            {
                IsLoadingNews = true;
            }

            ClearError();

            _logger?.LogInformation("Loading news articles (page 1)");

            _currentPage = 1;
            var articles = await _newsService.GetTopHeadlinesAsync("us", PageSize, _currentPage);
            IsLoadingNews = false;

            Articles.Clear();
            foreach (var article in articles)
            {
                Articles.Add(article);
            }

            CanLoadMore = articles.Count > 0;

            _logger?.LogInformation("Loaded {Count} news articles, CanLoadMore: {CanLoadMore}", articles.Count, CanLoadMore);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading news");
            ShowError("Failed to load news. Please try again.");
        }
        finally
        {
            IsLoadingNews = false;
        }
    }

    [RelayCommand]
    private async Task LoadMoreNewsAsync()
    {
        if (IsLoadingMore || !CanLoadMore)
        {
            _logger?.LogWarning("LoadMore blocked: IsLoadingMore={IsLoadingMore}, CanLoadMore={CanLoadMore}", IsLoadingMore, CanLoadMore);
            return;
        }

        try
        {
            IsLoadingMore = true;
            _categoryIndex++;

            if (_categoryIndex >= _categories.Length)
            {
                CanLoadMore = false;
                _logger?.LogInformation("All categories loaded");
                return;
            }

            var category = _categories[_categoryIndex];
            _logger?.LogInformation("Loading more news with category: {Category}", category);

            var articles = await _newsService.GetTopHeadlinesByCategoryAsync(category, 10);

            if (articles.Any())
            {
                foreach (var article in articles)
                {
                    // Avoid duplicates
                    if (!Articles.Any(a => a.ArticleId == article.ArticleId))
                    {
                        Articles.Add(article);
                    }
                }

                _logger?.LogInformation("Loaded {Count} more articles (category: {Category})", articles.Count, category);
            }
            else
            {
                _logger?.LogWarning("No articles for category: {Category}", category);
            }

            CanLoadMore = _categoryIndex < _categories.Length - 1;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading more news");
            _categoryIndex--;
            ShowError("Failed to load more news.");
        }
        finally
        {
            IsLoadingMore = false;
        }
    }

    [RelayCommand]
    private async Task RefreshNewsAsync()
    {
        if (IsLoadingNews)
        {
            _logger?.LogWarning("Refresh blocked: IsLoadingNews=true");
            IsRefreshing = false;
            return;
        }

        CancellationTokenSource? cts = null;

        try
        {
            IsRefreshing = true;
            ClearError();

            _logger?.LogInformation("Refreshing news articles");

            _currentPage = 1;
            _categoryIndex = 0;

            cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));

            var articles = await _newsService.GetTopHeadlinesAsync("us", PageSize, _currentPage);

            if (cts.Token.IsCancellationRequested)
            {
                _logger?.LogWarning("Refresh cancelled by timeout");
                ShowError("Request timeout. Please try again.");
                return;
            }

            Articles.Clear();
            foreach (var article in articles)
            {
                Articles.Add(article);
            }

            CanLoadMore = true;

            _logger?.LogInformation("Refreshed {Count} news articles", articles.Count);
        }
        catch (OperationCanceledException)
        {
            _logger?.LogWarning("Refresh operation cancelled");
            ShowError("Request timeout. Please try again.");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error refreshing news");
            ShowError("Failed to refresh news. Please try again.");
        }
        finally
        {
            IsRefreshing = false;
            cts?.Dispose();
            _logger?.LogInformation("Refresh completed, IsRefreshing={IsRefreshing}", IsRefreshing);
        }
    }

    [RelayCommand]
    private async Task SelectArticleAsync(NewsArticleDto article)
    {
        if (article == null)
            return;

        try
        {
            await Shell.Current.GoToAsync("newsdetail", new Dictionary<string, object>
            {
                { "Article", article }
            });
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error navigating to article detail");
        }
    }
}
