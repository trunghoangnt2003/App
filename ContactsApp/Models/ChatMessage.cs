using MongoDB.Bson;

namespace ContactsApp.Models;

public class ChatMessage
{
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();
    public string Message { get; set; } = string.Empty;
    public bool IsFromUser { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string UserId { get; set; } = string.Empty;
}

public class ChatMessageDto
{
    public string? message { get; set; }
    public bool isFromUser { get; set; }
    public string? timestamp { get; set; }
    public string? userId { get; set; }
}
