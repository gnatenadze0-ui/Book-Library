using System.Text.Json.Serialization;
using BookManagement.Validation;

namespace BookManagement.Models;

/// <summary>
/// A digital book. It IS a <see cref="Book"/> (inheritance), so it already has a
/// title, author, year, genre, page count and description - we only add what is
/// new: file size and format.
/// </summary>
public class EBook : Book
{
    /// <summary>File size in megabytes.</summary>
    public double FileSizeMb { get; private set; }

    /// <summary>File format (PDF, EPUB or MOBI).</summary>
    public EBookFormat Format { get; private set; }

    /// <summary>Creates a new e-book. Throws <see cref="ArgumentException"/> if a value is invalid.</summary>
    /// <param name="title">The book title.</param>
    /// <param name="author">The author's name.</param>
    /// <param name="publicationYear">The year of publication.</param>
    /// <param name="genre">The book genre.</param>
    /// <param name="pageCount">How many pages the book has.</param>
    /// <param name="description">A short text about the book.</param>
    /// <param name="fileSizeMb">File size in megabytes.</param>
    /// <param name="format">File format.</param>
    [JsonConstructor]
    public EBook(
        string title,
        string author,
        int publicationYear,
        Genre genre,
        int pageCount,
        string? description,
        double fileSizeMb,
        EBookFormat format)
        : base(title, author, publicationYear, genre, pageCount, description) // reuse the Book constructor (and its validation)
    {
        ThrowIfInvalid(InputValidator.ValidateFileSize(fileSizeMb), nameof(fileSizeMb));

        FileSizeMb = fileSizeMb;
        Format = format;
    }

    /// <summary>Overrides the base version so an e-book shows "E-Book" instead of "Book".</summary>
    public override string GetCategory() => "E-Book";

    /// <summary>Overrides the base version to show the format and file size.</summary>
    public override string GetExtraInfo() =>
        $"{Format.ToString().ToUpper()}, {FileSizeMb:0.##} MB";

    /// <summary>Same as the base description, plus the e-book information.</summary>
    public override string GetDetails() =>
        $"{base.GetDetails()} [{GetExtraInfo()}]";
}
