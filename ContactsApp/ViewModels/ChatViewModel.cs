using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Models;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;

namespace ContactsApp.ViewModels;

public partial class ChatViewModel : BaseViewModel
{
    private readonly IChatService _chatService;
    private readonly IAuthService _authService;
    private readonly ILogger<ChatViewModel>? _logger;

    [ObservableProperty]
    private string messageText = string.Empty;

    [ObservableProperty]
    private bool isSending = false;

    [ObservableProperty]
    private string userId = string.Empty;

    public ObservableCollection<ChatMessage> Messages { get; } = new();

    public ChatViewModel(
        IChatService chatService,
        IAuthService authService,
        ILogger<ChatViewModel>? logger = null)
    {
        _chatService = chatService ?? throw new ArgumentNullException(nameof(chatService));
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _logger = logger;
    }

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();
        await LoadChatHistoryAsync();
    }

    private async Task LoadChatHistoryAsync()
    {
        try
        {
            UserId = await _authService.GetUserIdAsync() ?? string.Empty;

            if (string.IsNullOrEmpty(UserId))
                return;

            var history = await _chatService.LoadChatHistoryAsync(UserId);
            
            Messages.Clear();
            foreach (var message in history)
            {
                Messages.Add(message);
            }

            _logger?.LogInformation("Loaded {Count} messages from chat history", history.Count);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading chat history");
        }
    }

    [RelayCommand]
    private async Task SendMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(MessageText))
            return;

        try
        {
            IsSending = true;

            // Verify user is authenticated
            if (string.IsNullOrEmpty(UserId))
            {
                _logger?.LogError("Cannot send message: UserId is empty");
                ShowError("You must be signed in to send messages");
                return;
            }

            // Add user message
            var userMessage = new ChatMessage
            {
                Message = MessageText.Trim(),
                IsFromUser = true,
                Timestamp = DateTime.Now,
                UserId = UserId
            };
            Messages.Add(userMessage);

            var userInput = MessageText.Trim();
            MessageText = string.Empty;

            // Get AI response
            var aiResponse = await _chatService.SendMessageToAIAsync(userInput);

            // Add AI response
            var aiMessage = new ChatMessage
            {
                Message = aiResponse,
                IsFromUser = false,
                Timestamp = DateTime.Now,
                UserId = UserId
            };
            Messages.Add(aiMessage);

            // Save to Firebase (with better error handling)
            try
            {
                _logger?.LogInformation("Attempting to save chat history for user {UserId}, {Count} messages", UserId, Messages.Count);
                await _chatService.SaveChatHistoryAsync(UserId, Messages.ToList());
                _logger?.LogInformation("Chat history saved successfully");
            }
            catch (Exception saveEx)
            {
                _logger?.LogError(saveEx, "Failed to save chat history, but messages are displayed locally");
                // Don't throw - let user continue chatting even if save fails
                ShowError("Warning: Chat not saved to cloud. Check your connection.");
            }

            _logger?.LogInformation("Message sent and response received");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error sending message");
            ShowError("Error sending message: " + ex.Message);
        }
        finally
        {
            IsSending = false;
        }
    }

    [RelayCommand]
    private async Task ClearHistoryAsync()
    {
        try
        {
            var confirm = await Shell.Current.DisplayAlertAsync(
                "Clear Chat History",
                "Are you sure you want to clear all chat history?",
                "Yes",
                "No");

            if (!confirm)
                return;

            await _chatService.ClearChatHistoryAsync(UserId);
            Messages.Clear();

            _logger?.LogInformation("Chat history cleared");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error clearing chat history");
        }
    }
}
