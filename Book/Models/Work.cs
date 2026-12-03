using BookManagement.Validation;

namespace BookManagement.Models;

/// <summary>
/// The base class for everything in the library.
///
/// A "Work" is anything that has a title, an author and a publication year.
/// Book inherits from Work, and EBook inherits from Book.
///
/// This class is "abstract", which means you cannot create a Work directly
/// with "new Work(...)". You must create one of its child classes instead.
/// </summary>
public abstract class Work
{
    /// <summary>The title (for example "The Hobbit").</summary>
    public string Title { get; private set; }

    /// <summary>The author's name (for example "J.R.R. Tolkien").</summary>
    public string Author { get; private set; }

    /// <summary>The year it was published.</summary>
    public int PublicationYear { get; private set; }

    /// <summary>
    /// Creates a work and checks that the values are valid.
    /// "protected" means only child classes (Book, EBook) can call this constructor.
    /// </summary>
    protected Work(string title, string author, int publicationYear)
    {
        // Validate first. If something is wrong, we stop before saving bad data.
        ThrowIfInvalid(InputValidator.ValidateTitle(title), nameof(title));
        ThrowIfInvalid(InputValidator.ValidateAuthor(author), nameof(author));
        ThrowIfInvalid(InputValidator.ValidateYear(publicationYear), nameof(publicationYear));

        Title = title.Trim();
        Author = author.Trim();
        PublicationYear = publicationYear;
    }

    /// <summary>
    /// Returns the kind of work ("Book", "E-Book", ...).
    /// "virtual" means a child class can replace this with its own version.
    /// </summary>
    public virtual string GetCategory() => "Work";

    /// <summary>
    /// Returns extra information that only some works have.
    /// A normal book has none, so this is empty. EBook overrides it.
    /// </summary>
    public virtual string GetExtraInfo() => string.Empty;

    /// <summary>Returns a full one-line description.</summary>
    public virtual string GetDetails() =>
        $"\"{Title}\" by {Author} ({PublicationYear})";

    /// <summary>Lets us write Console.WriteLine(work) and get nice text.</summary>
    public override string ToString() => GetDetails();

    /// <summary>Small helper: throws an error when a validation message exists.</summary>
    protected static void ThrowIfInvalid(string? errorMessage, string parameterName)
    {
        if (errorMessage != null)
            throw new ArgumentException(errorMessage, parameterName);
    }
}
