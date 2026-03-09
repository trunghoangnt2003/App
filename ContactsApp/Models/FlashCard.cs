using MongoDB.Bson;
using Realms;

namespace ContactsApp.Models;

/// <summary>
/// Realm model for English vocabulary flashcards
/// </summary>
public class FlashCard : RealmObject
{
    [PrimaryKey]
    public ObjectId Id { get; set; } = ObjectId.GenerateNewId();
    
    public string EnglishWord { get; set; } = string.Empty;
    public string VietnameseWord { get; set; } = string.Empty;
    public string? Phonetic { get; set; } 
    public string? ExampleSentence { get; set; }
    public string? Category { get; set; } 
    public int DifficultyLevel { get; set; } = 1;
    public int TimesReviewed { get; set; } = 0;
    public int TimesCorrect { get; set; } = 0;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset LastReviewedAt { get; set; } = DateTimeOffset.Now;
}
