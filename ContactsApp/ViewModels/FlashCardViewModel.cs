using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Models;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;

namespace ContactsApp.ViewModels;

public partial class FlashCardViewModel : BaseViewModel
{
    private readonly IFlashCardService _flashCardService;
    private readonly ILogger<FlashCardViewModel>? _logger;

    [ObservableProperty]
    private FlashCardDto? currentCard;

    [ObservableProperty]
    private bool isFlipped = false;

    [ObservableProperty]
    private bool isQuizMode = false;

    [ObservableProperty]
    private string userAnswer = string.Empty;

    [ObservableProperty]
    private bool showResult = false;

    [ObservableProperty]
    private bool isCorrectAnswer = false;

    [ObservableProperty]
    private string resultMessage = string.Empty;

    [ObservableProperty]
    private int currentIndex = 0;

    [ObservableProperty]
    private int totalCards = 0;

    [ObservableProperty]
    private double rotationY = 0;

    public ObservableCollection<FlashCardDto> AllCards { get; } = new();

    public FlashCardViewModel(IFlashCardService flashCardService, ILogger<FlashCardViewModel>? logger = null)
    {
        _flashCardService = flashCardService ?? throw new ArgumentNullException(nameof(flashCardService));
        _logger = logger;
    }

    public override async Task InitializeAsync()
    {
        _ = LoadCardsAsync();
    }

    private async Task LoadCardsAsync()
    {
        try
        {
            IsLoading = true;

            var cards = _flashCardService.GetAllCards();
            
            AllCards.Clear();
            foreach (var card in cards)
            {
                AllCards.Add(card);
            }

            TotalCards = AllCards.Count;

            if (AllCards.Any())
            {
                CurrentIndex = 0;
                CurrentCard = AllCards[0];
            }

            _logger?.LogInformation("Loaded {Count} flashcards", TotalCards);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading flashcards");
            ShowError("Failed to load flashcards");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task FlipCardAsync()
    {
        if (CurrentCard == null || IsQuizMode) return;

        const int animationDuration = 300;
        const int frameRate = 60;
        const int totalFrames = (animationDuration * frameRate) / 1000;
        const int delayPerFrame = animationDuration / totalFrames;

        double startRotation = RotationY;
        double targetRotation = IsFlipped ? 0 : 180;

        for (int frame = 0; frame <= totalFrames; frame++)
        {
            double progress = (double)frame / totalFrames;
            double easedProgress = EaseInOutCubic(progress);
            RotationY = startRotation + (easedProgress * (targetRotation - startRotation));
            if (frame == totalFrames / 2)
            {
                IsFlipped = !IsFlipped;
            }

            await Task.Delay(delayPerFrame);
        }

        RotationY = targetRotation;
    }

    private static double EaseInOutCubic(double t)
    {
        return t < 0.5 ? 4 * t * t * t : 1 - Math.Pow(-2 * t + 2, 3) / 2;
    }

    [RelayCommand]
    private async Task SpeakWordAsync()
    {
        if (CurrentCard == null) return;

        try
        {
            var word = IsFlipped ? CurrentCard.VietnameseWord : CurrentCard.EnglishWord;
            var language = IsFlipped ? "vi-VN" : "en-US";

            await _flashCardService.SpeakWordAsync(word, language);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error speaking word");
        }
    }

    [RelayCommand]
    private void NextCard()
    {
        if (AllCards.Count == 0) return;

        ResetCardState();
        CurrentIndex = (CurrentIndex + 1) % AllCards.Count;
        CurrentCard = AllCards[CurrentIndex];
    }

    [RelayCommand]
    private void PreviousCard()
    {
        if (AllCards.Count == 0) return;

        ResetCardState();
        CurrentIndex = CurrentIndex == 0 ? AllCards.Count - 1 : CurrentIndex - 1;
        CurrentCard = AllCards[CurrentIndex];
    }

    [RelayCommand]
    private void ToggleMode()
    {
        IsQuizMode = !IsQuizMode;
        ResetCardState();
    }

    [RelayCommand]
    private void CheckAnswer()
    {
        if (CurrentCard == null || string.IsNullOrWhiteSpace(UserAnswer)) return;

        var correct = _flashCardService.CheckAnswer(UserAnswer, CurrentCard.EnglishWord);
        IsCorrectAnswer = correct;
        ShowResult = true;

        if (correct)
        {
            ResultMessage = "Correct! Excellent!";
            _flashCardService.RecordAnswer(CurrentCard.Id, true);
        }
        else
        {
            ResultMessage = $"Wrong! The correct answer is: {CurrentCard.EnglishWord}";
            _flashCardService.RecordAnswer(CurrentCard.Id, false);
        }

        _logger?.LogInformation("Quiz answer: {Answer}, Correct: {IsCorrect}", UserAnswer, correct);
    }

    [RelayCommand]
    private async Task NextQuestionAsync()
    {
        if (IsCorrectAnswer)
        {
            await Task.Delay(1500);
        }

        ResetCardState();
        NextCard();
    }

    private void ResetCardState()
    {
        IsFlipped = false;
        RotationY = 0;
        UserAnswer = string.Empty;
        ShowResult = false;
        IsCorrectAnswer = false;
        ResultMessage = string.Empty;
    }
}
