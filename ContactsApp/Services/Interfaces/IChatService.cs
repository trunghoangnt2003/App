using ContactsApp.Models;

namespace ContactsApp.Services;

public interface IChatService
{
    Task<string> SendMessageToAIAsync(string userMessage);
    Task<List<ChatMessage>> LoadChatHistoryAsync(string userId);
    Task SaveChatHistoryAsync(string userId, List<ChatMessage> messages);
    Task ClearChatHistoryAsync(string userId);
}
