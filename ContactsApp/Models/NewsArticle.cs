using MongoDB.Bson;
using Realms;

namespace ContactsApp.Models;

/// <summary>
/// Realm model for caching news articles
/// </summary>
public class NewsArticle : RealmObject
{
    [PrimaryKey]
    public ObjectId Id { get; set; } = ObjectId.GenerateNewId();
    
    public string ArticleId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string SourceName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string UrlToImage { get; set; } = string.Empty;
    public string PublishedAt { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTimeOffset CachedAt { get; set; } = DateTimeOffset.Now;
}
