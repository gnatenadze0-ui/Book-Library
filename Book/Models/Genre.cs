using System.Text.Json.Serialization;

namespace BookManagement.Models;

/// <summary>
/// The genres a book can have.
/// An enum is a fixed list of allowed values, so the user cannot type nonsense.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))] // saved as "Fantasy" instead of 0 in the JSON file
public enum Genre
{
    Fantasy,
    ScienceFiction,
    Horror,
    Mystery,
    Romance,
    Thriller,
    Historical,
    Biography,
    NonFiction,
    Other
}

/// <summary>
/// Turns enum values into nice text for the screen.
/// For example: ScienceFiction becomes "Science Fiction".
/// </summary>
public static class GenreNames
{
    public static string GetName(Genre genre) => genre switch
    {
        Genre.ScienceFiction => "Science Fiction",
        Genre.NonFiction => "Non-Fiction",
        _ => genre.ToString()
    };
}
