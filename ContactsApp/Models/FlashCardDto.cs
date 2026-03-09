namespace ContactsApp.Models;

public class FlashCardDto
{
    public string Id { get; set; } = string.Empty;
    public string EnglishWord { get; set; } = string.Empty;
    public string VietnameseWord { get; set; } = string.Empty;
    public string? Phonetic { get; set; }
    public string? ExampleSentence { get; set; }
    public string? Category { get; set; }
    public int DifficultyLevel { get; set; } = 1;
    public int TimesReviewed { get; set; } = 0;
    public int TimesCorrect { get; set; } = 0;
    
    // Calculated properties
    public double SuccessRate => TimesReviewed > 0 
        ? (double)TimesCorrect / TimesReviewed * 100 
        : 0;
    
    public string DifficultyText => DifficultyLevel switch
    {
        1 => "⭐ Easy",
        2 => "⭐⭐ Medium",
        3 => "⭐⭐⭐ Hard",
        4 => "⭐⭐⭐⭐ Expert",
        5 => "⭐⭐⭐⭐⭐ Master",
        _ => "Unknown"
    };
}
