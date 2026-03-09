using System.Text;
using System.Text.Json;
using ContactsApp.Models;
using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Extensions.Logging;

namespace ContactsApp.Services;

public class ChatService : IChatService
{
    private readonly ILogger<ChatService>? _logger;
    private readonly IConfigurationService _configService;
    private readonly IAuthService _authService;
    private readonly HttpClient _httpClient;
    private readonly string FirebaseDatabaseUrl;

    public ChatService(
        IConfigurationService configService,
        IAuthService authService,
        ILogger<ChatService>? logger = null)
    {
        _configService = configService;
        _authService = authService;
        _logger = logger;
        _httpClient = new HttpClient();

        FirebaseDatabaseUrl = _configService.GetFirebaseDatabaseUrl();
    }

    public async Task<string> SendMessageToAIAsync(string userMessage)
    {
        try
        {
            var apiKey = _configService.GetGeminiApiKey();
            
            if (string.IsNullOrEmpty(apiKey))
            {
                return "Gemini API key not configured. Please add it to appsettings.json";
            }
            return await Task.Run(async () =>
            {
                var url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent";

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("x-goog-api-key", apiKey);
                
                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = userMessage }
                            }
                        }
                    }
                };

                var jsonContent = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(url, content);
                var responseJson = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<GeminiResponse>(responseJson);
                    return result?.candidates?[0]?.content?.parts?[0]?.text ?? "Sorry, I couldn't generate a response.";
                }
                else
                {
                    _logger?.LogError("Gemini API error: {Response}", responseJson);
                    return $"Error from AI: {response.StatusCode}";
                }
            });
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error sending message to AI");
            return $"⚠️ Error: {ex.Message}";
        }
    }

    public async Task<List<ChatMessage>> LoadChatHistoryAsync(string userId)
    {
        try
        {
            return await Task.Run(async () =>
            {
                var firebaseClient = await GetAuthenticatedClientAsync().ConfigureAwait(false);

                var messages = await firebaseClient
                    .Child("chatHistory")
                    .Child(userId)
                    .OnceAsync<ChatMessageDto>()
                    .ConfigureAwait(false);

                if (messages == null || !messages.Any())
                    return new List<ChatMessage>();

                return messages
                    .Select(m => new ChatMessage
                    {
                        Id = m.Key,
                        Message = m.Object.message ?? "",
                        IsFromUser = m.Object.isFromUser,
                        Timestamp = DateTime.Parse(m.Object.timestamp ?? DateTime.Now.ToString("o")),
                        UserId = userId
                    })
                    .OrderBy(m => m.Timestamp)
                    .ToList();
            }).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading chat history");
            return new List<ChatMessage>();
        }
    }

    private async Task<FirebaseClient> GetAuthenticatedClientAsync()
    {
        var token = await _authService.GetAuthTokenAsync();

        if (!string.IsNullOrEmpty(token))
        {
            _logger?.LogInformation("Creating authenticated Firebase client");
            var options = new FirebaseOptions
            {
                AuthTokenAsyncFactory = () => Task.FromResult(token)
            };
            return new FirebaseClient(FirebaseDatabaseUrl, options);
        }

        _logger?.LogWarning("No auth token available, creating unauthenticated client");
        return new FirebaseClient(FirebaseDatabaseUrl);
    }
    public async Task SaveChatHistoryAsync(string userId, List<ChatMessage> messages)
    {
        try
        {
            await Task.Run(async () =>
            {
                var firebaseClient = await GetAuthenticatedClientAsync().ConfigureAwait(false);

                _logger?.LogInformation("Saving chat history for user {UserId}, {Count} messages", userId, messages.Count);

                var existingMessages = await firebaseClient
                    .Child("chatHistory")
                    .Child(userId)
                    .OnceAsync<ChatMessageDto>()
                    .ConfigureAwait(false);

                var existingIds = existingMessages?.Select(m => m.Key).ToHashSet() ?? new HashSet<string>();
                var newMessages = messages.Where(m => !existingIds.Contains(m.Id)).ToList();

                _logger?.LogInformation("Found {NewCount} new messages to save out of {TotalCount} total", 
                    newMessages.Count, messages.Count);

                foreach (var message in newMessages)
                {
                    var dto = new ChatMessageDto
                    {
                        message = message.Message,
                        isFromUser = message.IsFromUser,
                        timestamp = message.Timestamp.ToString("o"),
                        userId = userId
                    };
                    await firebaseClient
                        .Child("chatHistory")
                        .Child(userId)
                        .Child(message.Id)
                        .PutAsync(dto)
                        .ConfigureAwait(false);
                }

                _logger?.LogInformation("Chat history saved successfully for user {UserId}", userId);
            }).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error saving chat history for user {UserId}", userId);
            throw;
        }
    }

    public async Task ClearChatHistoryAsync(string userId)
    {
        try
        {
            await Task.Run(async () =>
            {
                var firebaseClient = await GetAuthenticatedClientAsync().ConfigureAwait(false);

                await firebaseClient
                    .Child("chatHistory")
                    .Child(userId)
                    .DeleteAsync()
                    .ConfigureAwait(false);

                _logger?.LogInformation("Chat history cleared for user {UserId}", userId);
            }).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error clearing chat history");
        }
    }

    private class GeminiResponse
    {
        public Candidate[]? candidates { get; set; }
    }

    private class Candidate
    {
        public Content? content { get; set; }
    }

    private class Content
    {
        public Part[]? parts { get; set; }
    }

    private class Part
    {
        public string? text { get; set; }
    }
}
