using System;

public class Reference
{
    private string _book;
    private int _chapter;
    private int _verse;
    private int _endVerse;

    public Reference(string reference)
    {
        // Expected format: "Book Chapter:Verse" or "Book Chapter:StartVerse-EndVerse"
        var parts = reference.Split(' ');
        _book = parts[0] + (parts.Length > 2 ? " " + parts[1] : ""); // Handles "2 Nephi"
        var chapterVerse = parts[^1].Split(':');
        _chapter = int.Parse(chapterVerse[0]);

        if (chapterVerse[1].Contains('-'))
        {
            var verses = chapterVerse[1].Split('-');
            _verse = int.Parse(verses[0]);
            _endVerse = int.Parse(verses[1]);
        }
        else
        {
            _verse = int.Parse(chapterVerse[1]);
            _endVerse = _verse;
        }
    }

    public string GetDisplayText()
    {
        if (_verse == _endVerse)
            return $"{_book} {_chapter}:{_verse}";
        else
            return $"{_book} {_chapter}:{_verse}-{_endVerse}";
    }
}
