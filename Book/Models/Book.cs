using System.Text.Json.Serialization;
using BookManagement.Validation;

namespace BookManagement.Models;

/// <summary>
/// A normal (paper) book. It inherits title, author and year from <see cref="Work"/>.
/// A book also has a genre, a page count and a description.
///
/// OOP concepts used here:
///  - INHERITANCE:  Book inherits from Work.
///  - POLYMORPHISM: EBook inherits from Book and overrides its methods.
///
/// The attributes below tell the JSON saver how to store Book and EBook
/// in Data/books.json. You can ignore them while learning the rest.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Book), "book")]
[JsonDerivedType(typeof(EBook), "ebook")]
public class Book : Work
{
    /// <summary>The genre (Fantasy, Horror, ...).</summary>
    public Genre Genre { get; private set; }

    /// <summary>How many pages the book has.</summary>
    public int PageCount { get; private set; }

    /// <summary>A short text about the book. It can be empty.</summary>
    public string Description { get; private set; }

    /// <summary>
    /// Creates a book. The title, author and year are checked by the Work constructor.
    /// The page count and description are checked here.
    /// </summary>
    [JsonConstructor] // tells the JSON loader to use this constructor when reading books.json
    public Book(
        string title,
        string author,
        int publicationYear,
        Genre genre,
        int pageCount,
        string? description)
        : base(title, author, publicationYear)
    {
        ThrowIfInvalid(InputValidator.ValidatePageCount(pageCount), nameof(pageCount));
        ThrowIfInvalid(InputValidator.ValidateDescription(description), nameof(description));

        Genre = genre;
        PageCount = pageCount;
        Description = description?.Trim() ?? "";
    }

    /// <summary>Overrides the base version so a book shows "Book".</summary>
    public override string GetCategory() => "Book";

    /// <summary>Adds the genre and page count to the normal description.</summary>
    public override string GetDetails()
    {
        string pageWord = PageCount == 1 ? "page" : "pages";
        return $"{base.GetDetails()} | {GenreNames.GetName(Genre)} | {PageCount} {pageWord}";
    }

    /// <summary>
    /// Checks whether another book is the same book
    /// (same title, author and year; upper/lower case is ignored).
    /// </summary>
    public bool IsSameAs(Book other) =>
        string.Equals(Title, other.Title, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(Author, other.Author, StringComparison.OrdinalIgnoreCase) &&
        PublicationYear == other.PublicationYear;
}
