using System.Text.Json;
using ContactsApp.Models;
using ContactsApp.Repositories;
using Microsoft.Extensions.Logging;

namespace ContactsApp.Services;

public class NewsService : INewsService
{
    private readonly INewsRepository _newsRepository;
    private readonly ILogger<NewsService>? _logger;
    private readonly HttpClient _httpClient;

    private readonly string ApiKey; 
    private readonly string BaseUrl;


    public NewsService(IConfigurationService configurationService,INewsRepository newsRepository, ILogger<NewsService>? logger = null)
    {
        _newsRepository = newsRepository;
        _logger = logger;
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

        ApiKey = configurationService.GetNewsApiKey();
        BaseUrl = configurationService.GetNewsBaseUrl();
    }

    public async Task<List<NewsArticleDto>> GetTopHeadlinesAsync(string country = "jp", int pageSize = 20, int page = 1)
    {
        try
        {
            if (page == 1 && _newsRepository.HasCachedNews())
            {
                _logger?.LogInformation("Returning cached news articles (page 1)");
                var cachedNews = _newsRepository.GetCachedNews();
                _ = Task.Run(async () => await FetchAndCacheNewsAsync(country, pageSize, page));

                return cachedNews;
            }
            return await FetchAndCacheNewsAsync(country, pageSize, page);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting news");
            return page == 1 ? _newsRepository.GetCachedNews() : new List<NewsArticleDto>();
        }
    }

    private async Task<List<NewsArticleDto>> FetchAndCacheNewsAsync(string country, int pageSize, int page)
    {
        try
        {
            var maxArticles = pageSize * page;
            var url = $"{BaseUrl}?country={country}&max={maxArticles}&apikey={ApiKey}&lang=en";
            _logger?.LogInformation("Fetching news from API (page {Page})", page);

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            var response = await _httpClient.GetAsync(url, cts.Token).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                _logger?.LogError("News API error: {StatusCode}, Response: {Error}", response.StatusCode, errorContent);
                return page == 1 ? _newsRepository.GetCachedNews() : new List<NewsArticleDto>();
            }

            var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            var newsResponse = JsonSerializer.Deserialize<GNewsApiResponse>(json);

            if (newsResponse?.articles != null && newsResponse.articles.Any())
            {
                var allArticles = newsResponse.articles
                    .Select(a => new NewsArticleDto
                    {
                        ArticleId = a.url ?? Guid.NewGuid().ToString(),
                        Title = a.title ?? "No title",
                        Description = a.description ?? "",
                        Author = a.source?.name ?? "Unknown",
                        SourceName = a.source?.name ?? "Unknown Source",
                        Url = a.url ?? "",
                        UrlToImage = a.image ?? "",
                        PublishedAt = a.publishedAt ?? DateTime.Now.ToString("o"),
                        Content = a.content ?? ""
                    })
                    .ToList();

                // For page 1, save to cache
                if (page == 1)
                {
                    var firstPage = allArticles.Take(pageSize).ToList();
                    _newsRepository.SaveNewsCache(firstPage);
                    _logger?.LogInformation("Cached {Count} articles (page 1)", firstPage.Count);
                    return firstPage;
                }

                // For page > 1, skip previous pages
                var skipCount = pageSize * (page - 1);
                var pageArticles = allArticles.Skip(skipCount).Take(pageSize).ToList();
                _logger?.LogInformation("Fetched {Count} articles (page {Page})", pageArticles.Count, page);
                return pageArticles;
            }

            return new List<NewsArticleDto>();
        }
        catch (TaskCanceledException)
        {
            _logger?.LogWarning("News API request timeout (15 seconds)");
            return page == 1 ? _newsRepository.GetCachedNews() : new List<NewsArticleDto>();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error fetching news from API");
            return page == 1 ? _newsRepository.GetCachedNews() : new List<NewsArticleDto>();
        }
    }

    public async Task<List<NewsArticleDto>> GetTopHeadlinesByCategoryAsync(string category, int pageSize = 10)
    {
        try
        {
            var url = $"{BaseUrl}?category={category}&max={pageSize}&apikey={ApiKey}&lang=en";
            _logger?.LogInformation("Fetching news for category: {Category}", category);

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            var response = await _httpClient.GetAsync(url, cts.Token).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                _logger?.LogError("News API error for category {Category}: {StatusCode}", category, response.StatusCode);
                return new List<NewsArticleDto>();
            }

            var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            var newsResponse = JsonSerializer.Deserialize<GNewsApiResponse>(json);

            if (newsResponse?.articles != null && newsResponse.articles.Any())
            {
                var articles = newsResponse.articles
                    .Select(a => new NewsArticleDto
                    {
                        ArticleId = a.url ?? Guid.NewGuid().ToString(),
                        Title = a.title ?? "No title",
                        Description = a.description ?? "",
                        Author = a.source?.name ?? "Unknown",
                        SourceName = a.source?.name ?? "Unknown Source",
                        Url = a.url ?? "",
                        UrlToImage = a.image ?? "",
                        PublishedAt = a.publishedAt ?? DateTime.Now.ToString("o"),
                        Content = a.content ?? ""
                    })
                    .ToList();

                _logger?.LogInformation("Fetched {Count} articles for category {Category}", articles.Count, category);
                return articles;
            }

            return new List<NewsArticleDto>();
        }
        catch (TaskCanceledException)
        {
            _logger?.LogWarning("News API timeout for category: {Category}", category);
            return new List<NewsArticleDto>();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error fetching news for category: {Category}", category);
            return new List<NewsArticleDto>();
        }
    }

    private class GNewsApiResponse
    {
        public int totalArticles { get; set; }
        public List<Article>? articles { get; set; }
    }

    private class Article
    {
        public string? title { get; set; }
        public string? description { get; set; }
        public string? content { get; set; }
        public string? url { get; set; }
        public string? image { get; set; }
        public string? publishedAt { get; set; }
        public Source? source { get; set; }
    }

    private class Source
    {
        public string? name { get; set; }
        public string? url { get; set; }
    }
}
