using ContactsApp.Models;

namespace ContactsApp.Repositories;

public interface INewsRepository
{
    List<NewsArticleDto> GetCachedNews();
    void SaveNewsCache(List<NewsArticleDto> articles);
    void ClearNewsCache();
    bool HasCachedNews();
}
