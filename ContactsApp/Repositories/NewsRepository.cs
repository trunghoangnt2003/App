using ContactsApp.Models;
using Microsoft.Extensions.Logging;

namespace ContactsApp.Repositories;

public class NewsRepository : INewsRepository
{
    private readonly IRealmDatabase _realmDatabase;
    private readonly ILogger<NewsRepository>? _logger;

    public NewsRepository(IRealmDatabase realmDatabase, ILogger<NewsRepository>? logger = null)
    {
        _realmDatabase = realmDatabase;
        _logger = logger;
    }

    public List<NewsArticleDto> GetCachedNews()
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();
            var articles = realm.All<NewsArticle>()
                .OrderByDescending(a => a.CachedAt)
                .ToList();

            _logger?.LogInformation("Retrieved {Count} cached news articles", articles.Count);

            // Convert to DTO
            return articles.Select(a => new NewsArticleDto
            {
                ArticleId = a.ArticleId,
                Title = a.Title,
                Description = a.Description,
                Author = a.Author,
                SourceName = a.SourceName,
                Url = a.Url,
                UrlToImage = a.UrlToImage,
                PublishedAt = a.PublishedAt,
                Content = a.Content
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting cached news");
            return new List<NewsArticleDto>();
        }
    }

    public void SaveNewsCache(List<NewsArticleDto> articles)
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();

            realm.Write(() =>
            {
                // Clear old cache
                var oldArticles = realm.All<NewsArticle>().ToList();
                foreach (var old in oldArticles)
                {
                    realm.Remove(old);
                }

                // Add new articles
                foreach (var article in articles)
                {
                    var newsArticle = new NewsArticle
                    {
                        ArticleId = article.ArticleId,
                        Title = article.Title,
                        Description = article.Description,
                        Author = article.Author,
                        SourceName = article.SourceName,
                        Url = article.Url,
                        UrlToImage = article.UrlToImage,
                        PublishedAt = article.PublishedAt,
                        Content = article.Content,
                        CachedAt = DateTimeOffset.Now
                    };

                    realm.Add(newsArticle);
                }
            });

            _logger?.LogInformation("Cached {Count} news articles", articles.Count);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error saving news cache");
        }
    }

    public void ClearNewsCache()
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();

            realm.Write(() =>
            {
                var articles = realm.All<NewsArticle>();
                realm.RemoveAll<NewsArticle>();
            });

            _logger?.LogInformation("News cache cleared");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error clearing news cache");
        }
    }

    public bool HasCachedNews()
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();
            return realm.All<NewsArticle>().Any();
        }
        catch
        {
            return false;
        }
    }
}
