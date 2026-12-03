using BookManagement.Models;
using BookManagement.Validation;

namespace BookManagement.UI;

/// <summary>
/// Small reusable tools for the console: colored messages, asking the user for
/// input until it is valid, and printing books and authors.
/// "static" means we never create an object of it - we just call ConsoleHelper.Something().
/// </summary>
public static class ConsoleHelper
{
    // ---------- Messages ----------

    /// <summary>Prints a big cyan heading.</summary>
    public static void PrintTitle(string text)
    {
        Console.WriteLine();
        PrintColored($"=== {text} ===", ConsoleColor.Cyan);
    }

    /// <summary>Prints a green success message.</summary>
    public static void PrintSuccess(string text) => PrintColored($"[OK] {text}", ConsoleColor.Green);

    /// <summary>Prints a red error message.</summary>
    public static void PrintError(string text) => PrintColored($"[Error] {text}", ConsoleColor.Red);

    /// <summary>Prints a yellow warning message.</summary>
    public static void PrintWarning(string text) => PrintColored($"[!] {text}", ConsoleColor.Yellow);

    /// <summary>Prints a gray information message.</summary>
    public static void PrintInfo(string text) => PrintColored(text, ConsoleColor.Gray);

    private static void PrintColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    // ---------- Reading input (with validation) ----------

    /// <summary>
    /// Asks for text again and again until the validator says it is OK.
    /// </summary>
    /// <param name="prompt">The question shown to the user.</param>
    /// <param name="validator">A method that returns an error message, or null if the text is valid.</param>
    /// <returns>The valid text, trimmed.</returns>
    public static string ReadValidatedText(string prompt, Func<string?, string?> validator)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            string? error = validator(input);

            if (error == null)
                return input?.Trim() ?? "";

            PrintError(error);
        }
    }

    /// <summary>
    /// Like ReadValidatedText, but pressing Enter keeps the current value.
    /// Used when editing a book.
    /// </summary>
    public static string ReadValidatedTextOrDefault(
        string prompt,
        string current,
        Func<string?, string?> validator)
    {
        while (true)
        {
            Console.Write($"{prompt} [{current}]: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            string? error = validator(input);

            if (error == null)
                return input.Trim();

            PrintError(error);
        }
    }

    /// <summary>
    /// Reads an optional description when editing a book.
    /// Pressing Enter keeps the current text; typing "-" clears it.
    /// </summary>
    public static string ReadDescriptionOrDefault(string prompt, string current)
    {
        while (true)
        {
            Console.Write($"{prompt} [{current}] (Enter = keep, - = clear): ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            if (input.Trim() == "-")
                return "";

            string? error = InputValidator.ValidateDescription(input);

            if (error == null)
                return input.Trim();

            PrintError(error);
        }
    }

    /// <summary>Asks for a publication year until a valid one is typed.</summary>
    public static int ReadValidatedYear(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? error = InputValidator.ValidateYearText(Console.ReadLine(), out int year);

            if (error == null)
                return year;

            PrintError(error);
        }
    }

    /// <summary>Like ReadValidatedYear, but pressing Enter keeps the current year.</summary>
    public static int ReadValidatedYearOrDefault(string prompt, int current)
    {
        while (true)
        {
            Console.Write($"{prompt} [{current}]: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            string? error = InputValidator.ValidateYearText(input, out int year);

            if (error == null)
                return year;

            PrintError(error);
        }
    }

    /// <summary>Asks for a page count until a valid one is typed.</summary>
    public static int ReadValidatedPageCount(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? error = InputValidator.ValidatePageCountText(Console.ReadLine(), out int pageCount);

            if (error == null)
                return pageCount;

            PrintError(error);
        }
    }

    /// <summary>Like ReadValidatedPageCount, but pressing Enter keeps the current count.</summary>
    public static int ReadValidatedPageCountOrDefault(string prompt, int current)
    {
        while (true)
        {
            Console.Write($"{prompt} [{current}]: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            string? error = InputValidator.ValidatePageCountText(input, out int pageCount);

            if (error == null)
                return pageCount;

            PrintError(error);
        }
    }

    /// <summary>
    /// Shows every genre with a number and asks the user to choose one.
    /// When editing, the current genre is shown and 0 keeps it.
    /// Enum.GetValues returns all values from the Genre enum.
    /// </summary>
    public static Genre ReadGenre(Genre? current = null)
    {
        Genre[] genres = Enum.GetValues<Genre>();

        if (current == null)
            Console.WriteLine("Genre:");
        else
            Console.WriteLine($"Genre (current: {GenreNames.GetName(current.Value)}):");

        for (int i = 0; i < genres.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {GenreNames.GetName(genres[i])}");
        }

        if (current != null)
            Console.WriteLine("  0. Keep current genre");

        int min = current == null ? 1 : 0;
        int choice = ReadNumberInRange("Choose genre: ", min, genres.Length);

        if (choice == 0 && current != null)
            return current.Value;

        return genres[choice - 1];
    }

    /// <summary>
    /// Shows every e-book format with a number and asks the user to choose one.
    /// When editing, the current format is shown and 0 keeps it.
    /// </summary>
    public static EBookFormat ReadEBookFormat(EBookFormat? current = null)
    {
        EBookFormat[] formats = Enum.GetValues<EBookFormat>();

        if (current == null)
            Console.WriteLine("Format:");
        else
            Console.WriteLine($"Format (current: {current.Value.ToString().ToUpper()}):");

        for (int i = 0; i < formats.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {formats[i].ToString().ToUpper()}");
        }

        if (current != null)
            Console.WriteLine("  0. Keep current format");

        int min = current == null ? 1 : 0;
        int choice = ReadNumberInRange("Choose format: ", min, formats.Length);

        if (choice == 0 && current != null)
            return current.Value;

        return formats[choice - 1];
    }

    /// <summary>Asks for a file size (MB) until a valid one is typed.</summary>
    public static double ReadValidatedFileSize(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? error = InputValidator.ValidateFileSizeText(Console.ReadLine(), out double size);

            if (error == null)
                return size;

            PrintError(error);
        }
    }

    /// <summary>Like ReadValidatedFileSize, but pressing Enter keeps the current size.</summary>
    public static double ReadValidatedFileSizeOrDefault(string prompt, double current)
    {
        while (true)
        {
            Console.Write($"{prompt} [{current:0.##}]: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            string? error = InputValidator.ValidateFileSizeText(input, out double size);

            if (error == null)
                return size;

            PrintError(error);
        }
    }

    /// <summary>Asks for a whole number between <paramref name="min"/> and <paramref name="max"/>.</summary>
    public static int ReadNumberInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine()?.Trim(), out int number) && number >= min && number <= max)
                return number;

            PrintError($"Please enter a number between {min} and {max}.");
        }
    }

    /// <summary>Asks a yes/no question. Returns true for "y", false for "n".</summary>
    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (y/n): ");
            string? answer = Console.ReadLine()?.Trim().ToLower();

            if (answer == "y" || answer == "yes") return true;
            if (answer == "n" || answer == "no") return false;

            PrintError("Please type y or n.");
        }
    }

    /// <summary>Pauses until the user presses a key, so they can read the screen.</summary>
    public static void WaitForKey()
    {
        Console.WriteLine();
        PrintInfo("Press any key to continue...");
        Console.ReadKey(true);
    }

    // ---------- Showing books ----------

    /// <summary>Prints a numbered list of all the given books.</summary>
    public static void PrintBooks(IReadOnlyList<Book> books)
    {
        if (books.Count == 0)
        {
            PrintWarning("No books to show.");
            return;
        }

        for (int i = 0; i < books.Count; i++)
        {
            Book book = books[i];

            // POLYMORPHISM in action: the same call behaves differently for Book and EBook.
            Console.WriteLine($"{i + 1}. [{book.GetCategory()}] {book.GetDetails()}");
        }

        Console.WriteLine();
        string bookWord = books.Count == 1 ? "book" : "books";
        PrintInfo($"Total: {books.Count} {bookWord}");
    }

    /// <summary>Prints all information about one book, including its description.</summary>
    public static void PrintBookDetails(Book book)
    {
        PrintTitle(book.Title);
        Console.WriteLine($"Author: {book.Author}");
        Console.WriteLine($"Year: {book.PublicationYear}");
        Console.WriteLine($"Genre: {GenreNames.GetName(book.Genre)}");
        Console.WriteLine($"Pages: {book.PageCount}");
        Console.WriteLine($"Type: {book.GetCategory()}");

        if (book is EBook ebook)
        {
            Console.WriteLine($"Format: {ebook.Format.ToString().ToUpper()}");
            Console.WriteLine($"File size: {ebook.FileSizeMb:0.##} MB");
        }

        Console.WriteLine();
        Console.WriteLine("Description:");
        if (string.IsNullOrWhiteSpace(book.Description))
            Console.WriteLine("  No description.");
        else
            Console.WriteLine(book.Description);
    }

    /// <summary>Prints a numbered list of authors and how many books each one has.</summary>
    public static void PrintAuthors(IReadOnlyList<AuthorSummary> authors)
    {
        if (authors.Count == 0)
        {
            PrintWarning("No authors to show.");
            return;
        }

        for (int i = 0; i < authors.Count; i++)
        {
            AuthorSummary author = authors[i];
            string bookWord = author.BookCount == 1 ? "book" : "books";
            Console.WriteLine($"{i + 1}. {author.Name} ({author.BookCount} {bookWord})");
        }

        Console.WriteLine();
        string authorWord = authors.Count == 1 ? "author" : "authors";
        PrintInfo($"Total: {authors.Count} {authorWord}");
    }
}
