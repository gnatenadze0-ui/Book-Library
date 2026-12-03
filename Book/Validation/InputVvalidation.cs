using System.Globalization;

namespace BookManagement.Validation;

/// <summary>
/// Central place for ALL validation rules of the application.
/// Every method returns an error message (string) when the value is invalid,
/// or <c>null</c> when the value is valid.
/// The same rules are used by the console UI (while typing) and by the
/// Work/Book classes (to protect themselves from bad data).
/// </summary>
public static class InputValidator
{
    /// <summary>Earliest publication year we accept.</summary>
    public const int MinYear = 1000;

    /// <summary>Latest publication year we accept (the current year).</summary>
    public static int MaxYear => DateTime.Now.Year;

    /// <summary>Smallest page count we accept.</summary>
    public const int MinPageCount = 1;

    /// <summary>Largest page count we accept.</summary>
    public const int MaxPageCount = 10_000;

    private const int MaxTitleLength = 200;
    private const int MaxAuthorLength = 100;
    private const int MaxDescriptionLength = 2000;
    private const double MaxFileSizeMb = 10_000;

    /// <summary>Checks a book title. Returns an error message, or null if valid.</summary>
    public static string? ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return "Title cannot be empty.";

        if (title.Trim().Length > MaxTitleLength)
            return $"Title is too long (maximum {MaxTitleLength} characters).";

        // A title like "1984" is fine, so letters OR digits are accepted.
        if (!title.Any(char.IsLetterOrDigit))
            return "Title must contain at least one letter or digit.";

        return null;
    }

    /// <summary>Checks an author name. Returns an error message, or null if valid.</summary>
    public static string? ValidateAuthor(string? author)
    {
        if (string.IsNullOrWhiteSpace(author))
            return "Author cannot be empty.";

        if (author.Trim().Length > MaxAuthorLength)
            return $"Author name is too long (maximum {MaxAuthorLength} characters).";

        if (!author.Any(char.IsLetter))
            return "Author must contain at least one letter.";

        return null;
    }

    /// <summary>
    /// Checks a book description. The description is optional,
    /// so an empty value is allowed.
    /// </summary>
    public static string? ValidateDescription(string? description)
    {
        if (description != null && description.Trim().Length > MaxDescriptionLength)
            return $"Description is too long (maximum {MaxDescriptionLength} characters).";

        return null;
    }

    /// <summary>Checks the text used in the search box.</summary>
    public static string? ValidateSearchText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "Please type something to search for.";

        return null;
    }

    /// <summary>Checks a publication year that is already a number.</summary>
    public static string? ValidateYear(int year)
    {
        if (year < MinYear || year > MaxYear)
            return $"Year must be between {MinYear} and {MaxYear}.";

        return null;
    }

    /// <summary>
    /// Checks a publication year typed by the user (text).
    /// If the text is valid, the parsed number is returned in <paramref name="year"/>.
    /// </summary>
    public static string? ValidateYearText(string? input, out int year)
    {
        year = 0;

        if (!int.TryParse(input?.Trim(), out year))
            return "Year must be a whole number, for example 1999.";

        return ValidateYear(year);
    }

    /// <summary>Checks a page count that is already a number.</summary>
    public static string? ValidatePageCount(int pageCount)
    {
        if (pageCount < MinPageCount || pageCount > MaxPageCount)
            return $"Page count must be between {MinPageCount} and {MaxPageCount}.";

        return null;
    }

    /// <summary>
    /// Checks a page count typed by the user (text).
    /// If the text is valid, the parsed number is returned in <paramref name="pageCount"/>.
    /// </summary>
    public static string? ValidatePageCountText(string? input, out int pageCount)
    {
        pageCount = 0;

        if (!int.TryParse(input?.Trim(), out pageCount))
            return "Page count must be a whole number, for example 320.";

        return ValidatePageCount(pageCount);
    }

    /// <summary>Checks a file size in megabytes (used by e-books).</summary>
    public static string? ValidateFileSize(double sizeMb)
    {
        if (double.IsNaN(sizeMb) || sizeMb <= 0 || sizeMb > MaxFileSizeMb)
            return $"File size must be greater than 0 and at most {MaxFileSizeMb} MB.";

        return null;
    }

    /// <summary>
    /// Checks a file size typed by the user (text). Accepts both "2.5" and "2,5".
    /// </summary>
    public static string? ValidateFileSizeText(string? input, out double sizeMb)
    {
        sizeMb = 0;
        string normalized = (input ?? "").Trim().Replace(',', '.');

        if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out sizeMb))
            return "File size must be a number, for example 2.5.";

        return ValidateFileSize(sizeMb);
    }
}
