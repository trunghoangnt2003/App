using ContactsApp.Models;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;

namespace ContactsApp.Repositories;

public class FlashCardRepository : IFlashCardRepository
{
    private readonly IRealmDatabase _realmDatabase;
    private readonly ILogger<FlashCardRepository>? _logger;

    public FlashCardRepository(IRealmDatabase realmDatabase, ILogger<FlashCardRepository>? logger = null)
    {
        _realmDatabase = realmDatabase;
        _logger = logger;
    }

    public List<FlashCardDto> GetAll()
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();
            return realm.All<FlashCard>()
                .OrderBy(c => c.Category)
                .ThenBy(c => c.DifficultyLevel)
                .Select(ConvertToDto)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting all flashcards");
            return new List<FlashCardDto>();
        }
    }

    public FlashCardDto? GetById(string id)
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();
            var card = realm.Find<FlashCard>(ObjectId.Parse(id));
            return card != null ? ConvertToDto(card) : null;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting flashcard by id");
            return null;
        }
    }

    public FlashCardDto? GetRandom()
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();
            var cards = realm.All<FlashCard>().ToList();
            if (!cards.Any()) return null;
            
            var random = new Random();
            var randomCard = cards[random.Next(cards.Count)];
            return ConvertToDto(randomCard);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting random flashcard");
            return null;
        }
    }

    public List<FlashCardDto> GetByCategory(string category)
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();
            return realm.All<FlashCard>()
                .Where(c => c.Category == category)
                .OrderBy(c => c.DifficultyLevel)
                .Select(ConvertToDto)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting flashcards by category");
            return new List<FlashCardDto>();
        }
    }

    public FlashCardDto Create(FlashCardDto dto)
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();
            var card = new FlashCard
            {
                EnglishWord = dto.EnglishWord,
                VietnameseWord = dto.VietnameseWord,
                Phonetic = dto.Phonetic,
                ExampleSentence = dto.ExampleSentence,
                Category = dto.Category,
                DifficultyLevel = dto.DifficultyLevel
            };

            realm.Write(() => realm.Add(card));
            return ConvertToDto(card);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error creating flashcard");
            throw;
        }
    }

    public FlashCardDto Update(string id, FlashCardDto dto)
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();
            var card = realm.Find<FlashCard>(ObjectId.Parse(id));
            if (card == null) throw new Exception("Card not found");

            realm.Write(() =>
            {
                card.EnglishWord = dto.EnglishWord;
                card.VietnameseWord = dto.VietnameseWord;
                card.Phonetic = dto.Phonetic;
                card.ExampleSentence = dto.ExampleSentence;
                card.Category = dto.Category;
                card.DifficultyLevel = dto.DifficultyLevel;
            });

            return ConvertToDto(card);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error updating flashcard");
            throw;
        }
    }

    public void UpdateReviewStats(string id, bool correct)
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();
            var card = realm.Find<FlashCard>(ObjectId.Parse(id));
            if (card == null) return;

            realm.Write(() =>
            {
                card.TimesReviewed++;
                if (correct) card.TimesCorrect++;
                card.LastReviewedAt = DateTimeOffset.Now;
            });
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error updating review stats");
        }
    }

    public bool Delete(string id)
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();
            var card = realm.Find<FlashCard>(ObjectId.Parse(id));
            if (card == null) return false;

            realm.Write(() => realm.Remove(card));
            return true;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error deleting flashcard");
            return false;
        }
    }

    public int Count()
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();
            return realm.All<FlashCard>().Count();
        }
        catch
        {
            return 0;
        }
    }

    public void SeedDefaultCards()
    {
        try
        {
            if (Count() > 0) return; // Already seeded

            var defaultCards = new[]
            {
                // Basic (1-10)
                new FlashCardDto { EnglishWord = "Hello", VietnameseWord = "Xin chào", Phonetic = "/həˈloʊ/", Category = "Basic", DifficultyLevel = 1, ExampleSentence = "Hello, how are you?" },
                new FlashCardDto { EnglishWord = "Thank you", VietnameseWord = "Cảm ơn", Phonetic = "/θæŋk juː/", Category = "Basic", DifficultyLevel = 1, ExampleSentence = "Thank you very much!" },
                new FlashCardDto { EnglishWord = "Goodbye", VietnameseWord = "Tạm biệt", Phonetic = "/ɡʊdˈbaɪ/", Category = "Basic", DifficultyLevel = 1, ExampleSentence = "Goodbye, see you later!" },
                new FlashCardDto { EnglishWord = "Yes", VietnameseWord = "Vâng", Phonetic = "/jes/", Category = "Basic", DifficultyLevel = 1, ExampleSentence = "Yes, I understand." },
                new FlashCardDto { EnglishWord = "No", VietnameseWord = "Không", Phonetic = "/noʊ/", Category = "Basic", DifficultyLevel = 1, ExampleSentence = "No, thank you." },
                new FlashCardDto { EnglishWord = "Please", VietnameseWord = "Làm ơn", Phonetic = "/pliːz/", Category = "Basic", DifficultyLevel = 1, ExampleSentence = "Please help me." },
                new FlashCardDto { EnglishWord = "Sorry", VietnameseWord = "Xin lỗi", Phonetic = "/ˈsɔːri/", Category = "Basic", DifficultyLevel = 1, ExampleSentence = "I'm sorry for being late." },
                new FlashCardDto { EnglishWord = "Water", VietnameseWord = "Nước", Phonetic = "/ˈwɔːtər/", Category = "Basic", DifficultyLevel = 1, ExampleSentence = "Can I have some water?" },
                new FlashCardDto { EnglishWord = "Food", VietnameseWord = "Thức ăn", Phonetic = "/fuːd/", Category = "Basic", DifficultyLevel = 1, ExampleSentence = "The food is delicious." },
                new FlashCardDto { EnglishWord = "Friend", VietnameseWord = "Bạn bè", Phonetic = "/frend/", Category = "Basic", DifficultyLevel = 1, ExampleSentence = "She is my best friend." },

                // Adjectives (11-20)
                new FlashCardDto { EnglishWord = "Beautiful", VietnameseWord = "Đẹp", Phonetic = "/ˈbjuːtɪfəl/", Category = "Adjective", DifficultyLevel = 2, ExampleSentence = "What a beautiful day!" },
                new FlashCardDto { EnglishWord = "Important", VietnameseWord = "Quan trọng", Phonetic = "/ɪmˈpɔːrtənt/", Category = "Adjective", DifficultyLevel = 2, ExampleSentence = "This is very important." },
                new FlashCardDto { EnglishWord = "Happy", VietnameseWord = "Vui vẻ", Phonetic = "/ˈhæpi/", Category = "Adjective", DifficultyLevel = 2, ExampleSentence = "I'm so happy today!" },
                new FlashCardDto { EnglishWord = "Sad", VietnameseWord = "Buồn", Phonetic = "/sæd/", Category = "Adjective", DifficultyLevel = 2, ExampleSentence = "Don't be sad." },
                new FlashCardDto { EnglishWord = "Big", VietnameseWord = "Lớn", Phonetic = "/bɪɡ/", Category = "Adjective", DifficultyLevel = 1, ExampleSentence = "That's a big house." },
                new FlashCardDto { EnglishWord = "Small", VietnameseWord = "Nhỏ", Phonetic = "/smɔːl/", Category = "Adjective", DifficultyLevel = 1, ExampleSentence = "I have a small dog." },
                new FlashCardDto { EnglishWord = "Good", VietnameseWord = "Tốt", Phonetic = "/ɡʊd/", Category = "Adjective", DifficultyLevel = 1, ExampleSentence = "That's a good idea!" },
                new FlashCardDto { EnglishWord = "Bad", VietnameseWord = "Xấu", Phonetic = "/bæd/", Category = "Adjective", DifficultyLevel = 1, ExampleSentence = "That's bad news." },
                new FlashCardDto { EnglishWord = "Hot", VietnameseWord = "Nóng", Phonetic = "/hɑːt/", Category = "Adjective", DifficultyLevel = 1, ExampleSentence = "It's very hot today." },
                new FlashCardDto { EnglishWord = "Cold", VietnameseWord = "Lạnh", Phonetic = "/koʊld/", Category = "Adjective", DifficultyLevel = 1, ExampleSentence = "The weather is cold." },

                // Verbs (21-30)
                new FlashCardDto { EnglishWord = "Understand", VietnameseWord = "Hiểu", Phonetic = "/ˌʌndərˈstænd/", Category = "Verb", DifficultyLevel = 2, ExampleSentence = "Do you understand me?" },
                new FlashCardDto { EnglishWord = "Learn", VietnameseWord = "Học", Phonetic = "/lɜːrn/", Category = "Verb", DifficultyLevel = 2, ExampleSentence = "I want to learn English." },
                new FlashCardDto { EnglishWord = "Speak", VietnameseWord = "Nói", Phonetic = "/spiːk/", Category = "Verb", DifficultyLevel = 2, ExampleSentence = "Can you speak English?" },
                new FlashCardDto { EnglishWord = "Listen", VietnameseWord = "Nghe", Phonetic = "/ˈlɪsən/", Category = "Verb", DifficultyLevel = 2, ExampleSentence = "Please listen carefully." },
                new FlashCardDto { EnglishWord = "Read", VietnameseWord = "Đọc", Phonetic = "/riːd/", Category = "Verb", DifficultyLevel = 2, ExampleSentence = "I love to read books." },
                new FlashCardDto { EnglishWord = "Write", VietnameseWord = "Viết", Phonetic = "/raɪt/", Category = "Verb", DifficultyLevel = 2, ExampleSentence = "Write your name here." },
                new FlashCardDto { EnglishWord = "Go", VietnameseWord = "Đi", Phonetic = "/ɡoʊ/", Category = "Verb", DifficultyLevel = 1, ExampleSentence = "Let's go to the park." },
                new FlashCardDto { EnglishWord = "Come", VietnameseWord = "Đến", Phonetic = "/kʌm/", Category = "Verb", DifficultyLevel = 1, ExampleSentence = "Come here, please." },
                new FlashCardDto { EnglishWord = "Eat", VietnameseWord = "Ăn", Phonetic = "/iːt/", Category = "Verb", DifficultyLevel = 1, ExampleSentence = "Let's eat dinner together." },
                new FlashCardDto { EnglishWord = "Drink", VietnameseWord = "Uống", Phonetic = "/drɪŋk/", Category = "Verb", DifficultyLevel = 1, ExampleSentence = "I want to drink some tea." },

                // Advanced (31-40)
                new FlashCardDto { EnglishWord = "Achievement", VietnameseWord = "Thành tựu", Phonetic = "/əˈtʃiːvmənt/", Category = "Advanced", DifficultyLevel = 3, ExampleSentence = "That's a great achievement!" },
                new FlashCardDto { EnglishWord = "Opportunity", VietnameseWord = "Cơ hội", Phonetic = "/ˌɑːpərˈtuːnəti/", Category = "Advanced", DifficultyLevel = 3, ExampleSentence = "Don't miss this opportunity." },
                new FlashCardDto { EnglishWord = "Knowledge", VietnameseWord = "Kiến thức", Phonetic = "/ˈnɑːlɪdʒ/", Category = "Advanced", DifficultyLevel = 3, ExampleSentence = "Knowledge is power." },
                new FlashCardDto { EnglishWord = "Perseverance", VietnameseWord = "Sự kiên trì", Phonetic = "/ˌpɜːrsəˈvɪrəns/", Category = "Advanced", DifficultyLevel = 4, ExampleSentence = "Success requires perseverance." },
                new FlashCardDto { EnglishWord = "Responsibility", VietnameseWord = "Trách nhiệm", Phonetic = "/rɪˌspɑːnsəˈbɪləti/", Category = "Advanced", DifficultyLevel = 3, ExampleSentence = "It's your responsibility." },
                new FlashCardDto { EnglishWord = "Experience", VietnameseWord = "Kinh nghiệm", Phonetic = "/ɪkˈspɪriəns/", Category = "Advanced", DifficultyLevel = 3, ExampleSentence = "I have 5 years of experience." },
                new FlashCardDto { EnglishWord = "Confidence", VietnameseWord = "Sự tự tin", Phonetic = "/ˈkɑːnfɪdəns/", Category = "Advanced", DifficultyLevel = 3, ExampleSentence = "She speaks with confidence." },
                new FlashCardDto { EnglishWord = "Determination", VietnameseWord = "Sự quyết tâm", Phonetic = "/dɪˌtɜːrmɪˈneɪʃən/", Category = "Advanced", DifficultyLevel = 4, ExampleSentence = "His determination impressed everyone." },
                new FlashCardDto { EnglishWord = "Communication", VietnameseWord = "Giao tiếp", Phonetic = "/kəˌmjuːnɪˈkeɪʃən/", Category = "Advanced", DifficultyLevel = 3, ExampleSentence = "Good communication is essential." },
                new FlashCardDto { EnglishWord = "Innovation", VietnameseWord = "Sự đổi mới", Phonetic = "/ˌɪnəˈveɪʃən/", Category = "Advanced", DifficultyLevel = 4, ExampleSentence = "Innovation drives progress." }
            };

            foreach (var card in defaultCards)
            {
                Create(card);
            }

            _logger?.LogInformation("Seeded {Count} default flashcards", defaultCards.Length);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error seeding default cards");
        }
    }

    private FlashCardDto ConvertToDto(FlashCard card)
    {
        return new FlashCardDto
        {
            Id = card.Id.ToString(),
            EnglishWord = card.EnglishWord,
            VietnameseWord = card.VietnameseWord,
            Phonetic = card.Phonetic,
            ExampleSentence = card.ExampleSentence,
            Category = card.Category,
            DifficultyLevel = card.DifficultyLevel,
            TimesReviewed = card.TimesReviewed,
            TimesCorrect = card.TimesCorrect
        };
    }
}
