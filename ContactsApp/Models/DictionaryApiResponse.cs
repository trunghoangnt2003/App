namespace ContactsApp.Models;

/// <summary>
/// Response model from Free Dictionary API
/// https://api.dictionaryapi.dev/api/v2/entries/en/{word}
/// </summary>
public class DictionaryApiResponse
{
    public string word { get; set; } = string.Empty;
    public string? phonetic { get; set; }
    public List<PhoneticInfo>? phonetics { get; set; }
    public List<Meaning>? meanings { get; set; }
}

public class PhoneticInfo
{
    public string? text { get; set; }
    public string? audio { get; set; }
}

public class Meaning
{
    public string partOfSpeech { get; set; } = string.Empty;
    public List<Definition>? definitions { get; set; }
    public List<string>? synonyms { get; set; }
    public List<string>? antonyms { get; set; }
}

public class Definition
{
    public string definition { get; set; } = string.Empty;
    public string? example { get; set; }
}
