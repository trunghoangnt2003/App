using ContactsApp.Models;

namespace ContactsApp.Services;

public interface INewsService
{
    Task<List<NewsArticleDto>> GetTopHeadlinesAsync(string country = "us", int pageSize = 20, int page = 1);
    Task<List<NewsArticleDto>> GetTopHeadlinesByCategoryAsync(string category, int pageSize = 10);
}
