using ContactsApp.Models;
using ContactsApp.Repositories;
using Microsoft.Extensions.Logging;

namespace ContactsApp.Services;

public class FlashCardService : IFlashCardService
{
    private readonly IFlashCardRepository _repository;
    private readonly IDictionaryApiService _dictionaryApi;
    private readonly ILogger<FlashCardService>? _logger;

    public FlashCardService(
        IFlashCardRepository repository,
        IDictionaryApiService dictionaryApi,
        ILogger<FlashCardService>? logger = null)
    {
        _repository = repository;
        _dictionaryApi = dictionaryApi;
        _logger = logger;

        // Seed from Dictionary API on first run
        Task.Run(async () => await SeedFromDictionaryApiAsync());
    }

    public List<FlashCardDto> GetAllCards()
    {
        try
        {
            return _repository.GetAll();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting all cards");
            return new List<FlashCardDto>();
        }
    }

    public FlashCardDto? GetRandomCard()
    {
        try
        {
            return _repository.GetRandom();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting random card");
            return null;
        }
    }

    public void RecordAnswer(string cardId, bool correct)
    {
        try
        {
            _repository.UpdateReviewStats(cardId, correct);
            _logger?.LogInformation("Recorded answer for card {CardId}: {Result}", cardId, correct ? "Correct" : "Wrong");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error recording answer");
        }
    }

    public async Task SpeakWordAsync(string word, string language = "en-US")
    {
        try
        {
            var locales = await TextToSpeech.Default.GetLocalesAsync();
            var locale = locales.FirstOrDefault(l => l.Language.StartsWith(language)) ?? locales.First();

            var options = new SpeechOptions
            {
                Pitch = 1.0f,
                Volume = 1.0f,
                Locale = locale
            };

            await TextToSpeech.Default.SpeakAsync(word, options);
            _logger?.LogInformation("Speaking: {Word} in {Language}", word, language);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error speaking word");
        }
    }

    public bool CheckAnswer(string userAnswer, string correctAnswer)
    {
        if (string.IsNullOrWhiteSpace(userAnswer) || string.IsNullOrWhiteSpace(correctAnswer))
            return false;
        var normalizedUserAnswer = userAnswer.Trim().ToLowerInvariant();
        var normalizedCorrect = correctAnswer.Trim().ToLowerInvariant();

        return normalizedUserAnswer == normalizedCorrect;
    }

    public async Task<FlashCardDto?> FetchWordFromDictionaryAsync(string englishWord, string vietnameseWord, string category = "Basic", int difficulty = 1)
    {
        try
        {
            var result = await _dictionaryApi.LookupWordAsync(englishWord);

            if (result == null)
            {
                _logger?.LogWarning("Word not found in dictionary: {Word}", englishWord);
                return null;
            }

            // Get phonetic
            var phonetic = result.phonetic ?? result.phonetics?.FirstOrDefault()?.text ?? "";

            // Get first definition and example
            var firstMeaning = result.meanings?.FirstOrDefault();
            var firstDefinition = firstMeaning?.definitions?.FirstOrDefault();
            var example = firstDefinition?.example ?? "";

            // Determine category from part of speech
            var partOfSpeech = firstMeaning?.partOfSpeech ?? category;
            var autoCategory = partOfSpeech switch
            {
                "noun" => "Noun",
                "verb" => "Verb",
                "adjective" => "Adjective",
                "adverb" => "Adverb",
                _ => category
            };

            var card = new FlashCardDto
            {
                EnglishWord = englishWord,
                VietnameseWord = vietnameseWord,
                Phonetic = phonetic,
                ExampleSentence = example,
                Category = autoCategory,
                DifficultyLevel = difficulty
            };

            _logger?.LogInformation("Fetched word from dictionary: {Word}", englishWord);
            return card;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error fetching word from dictionary");
            return null;
        }
    }

    public async Task SeedFromDictionaryApiAsync()
    {
        try
        {
            if (_repository.Count() > 0)
            {
                _logger?.LogInformation("FlashCards already seeded, skipping");
                return;
            }

            _logger?.LogInformation("Seeding flashcards from Dictionary API...");

            // List of common words with Vietnamese translations
            var wordsToSeed = new Dictionary<string, string>
            {
                // Basic (1-10)
                { "Hello", "Xin chào" },
                { "Water", "Nước" },
                { "Food", "Thức ăn" },
                { "Friend", "Bạn bè" },
                { "Family", "Gia đình" },
                { "House", "Nhà" },
                { "School", "Trường học" },
                { "Book", "Sách" },
                { "Phone", "Điện thoại" },
                { "Computer", "Máy tính" },

                // Adjectives (11-20)
                { "Beautiful", "Đẹp" },
                { "Important", "Quan trọng" },
                { "Happy", "Vui vẻ" },
                { "Sad", "Buồn" },
                { "Big", "Lớn" },
                { "Small", "Nhỏ" },
                { "Good", "Tốt" },
                { "Bad", "Xấu" },
                { "Hot", "Nóng" },
                { "Cold", "Lạnh" },

                // Verbs (21-30)
                { "Understand", "Hiểu" },
                { "Learn", "Học" },
                { "Speak", "Nói" },
                { "Listen", "Nghe" },
                { "Read", "Đọc" },
                { "Write", "Viết" },
                { "Go", "Đi" },
                { "Come", "Đến" },
                { "Eat", "Ăn" },
                { "Drink", "Uống" },

                // Advanced (31-40)
                { "Achievement", "Thành tựu" },
                { "Opportunity", "Cơ hội" },
                { "Knowledge", "Kiến thức" },
                { "Experience", "Kinh nghiệm" },
                { "Confidence", "Sự tự tin" },
                { "Communication", "Giao tiếp" },
                { "Innovation", "Sự đổi mới" },
                { "Technology", "Công nghệ" },
                { "Education", "Giáo dục" },
                { "Development", "Phát triển" }
            };

            int count = 0;
            foreach (var (english, vietnamese) in wordsToSeed)
            {
                try
                {
                    var card = await FetchWordFromDictionaryAsync(english, vietnamese, "Basic", 1);

                    if (card != null)
                    {
                        _repository.Create(card);
                        count++;

                        // Add small delay to avoid rate limiting
                        await Task.Delay(500);
                    }
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error seeding word: {Word}", english);
                }
            }

            _logger?.LogInformation("Successfully seeded {Count} flashcards from Dictionary API", count);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error seeding from Dictionary API");
        }
    }
}
