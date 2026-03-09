using ContactsApp.Models;

namespace ContactsApp.Services;

public interface IFlashCardService
{
    List<FlashCardDto> GetAllCards();
    FlashCardDto? GetRandomCard();
    void RecordAnswer(string cardId, bool correct);
    Task SpeakWordAsync(string word, string language = "en-US");
    bool CheckAnswer(string userAnswer, string correctAnswer);
    Task<FlashCardDto?> FetchWordFromDictionaryAsync(string englishWord, string vietnameseWord, string category = "Basic", int difficulty = 1);
    Task SeedFromDictionaryApiAsync();
}
