namespace ContactsApp.Models;

/// <summary>
/// DTO for transferring news article data between layers
/// </summary>
public class NewsArticleDto
{
    public string ArticleId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string SourceName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string UrlToImage { get; set; } = string.Empty;
    public string PublishedAt { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    
    // Formatted properties for UI
    public string PublishedDate 
    { 
        get
        {
            if (DateTime.TryParse(PublishedAt, out var date))
            {
                var timeAgo = DateTime.Now - date;
                if (timeAgo.TotalMinutes < 60)
                    return $"{(int)timeAgo.TotalMinutes}m ago";
                if (timeAgo.TotalHours < 24)
                    return $"{(int)timeAgo.TotalHours}h ago";
                if (timeAgo.TotalDays < 7)
                    return $"{(int)timeAgo.TotalDays}d ago";
                return date.ToString("MMM dd, yyyy");
            }
            return "Unknown";
        }
    }
    
    public string ImageUrl => string.IsNullOrEmpty(UrlToImage) 
        ? "dotnet_bot.png" // Use local placeholder
        : UrlToImage;
}
