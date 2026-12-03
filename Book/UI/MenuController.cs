using BookManagement.Models;
using BookManagement.Services;
using BookManagement.Validation;

namespace BookManagement.UI;

/// <summary>
/// The interactive menu. It talks to the user (UI) and passes the real job to
/// <see cref="BookManager"/> (logic). Keeping these two jobs apart is called
/// "separation of concerns".
/// </summary>
public class MenuController
{
    private const string AdminCode = "ADMIN";

    private readonly BookManager _bookManager;
    private UserRole _role = UserRole.Client;

    /// <summary>Creates the menu for the given book manager.</summary>
    /// <param name="bookManager">The object that manages the books.</param>
    public MenuController(BookManager bookManager)
    {
        _bookManager = bookManager;
    }

    /// <summary>Asks for the admin code, then shows the menu until Exit.</summary>
    public void Run()
    {
        ChooseRole();

        bool running = true;

        while (running)
        {
            ShowMenu();

            if (_role == UserRole.Admin)
            {
                int choice = ConsoleHelper.ReadNumberInRange("Choose an option: ", 0, 8);
                Console.WriteLine();
                running = HandleAdminChoice(choice);
            }
            else
            {
                int choice = ConsoleHelper.ReadNumberInRange("Choose an option: ", 0, 4);
                Console.WriteLine();
                running = HandleClientChoice(choice);
            }

            if (running)
                ConsoleHelper.WaitForKey();
        }

        ConsoleHelper.PrintInfo("Goodbye!");
    }

    /// <summary>
    /// Asks for the admin code.
    /// "ADMIN" opens admin mode; anything else continues as a client.
    /// </summary>
    private void ChooseRole()
    {
        Console.Clear();
        ConsoleHelper.PrintTitle("BOOK MANAGEMENT");
        Console.WriteLine("Enter the admin code to get admin rights.");
        Console.WriteLine("Press Enter to continue as a client.");
        Console.WriteLine();

        Console.Write("Admin code: ");
        string? code = Console.ReadLine();

        if (code?.Trim() == AdminCode)
        {
            _role = UserRole.Admin;
            ConsoleHelper.PrintSuccess("Admin mode.");
        }
        else
        {
            _role = UserRole.Client;

            if (string.IsNullOrWhiteSpace(code))
                ConsoleHelper.PrintInfo("Client mode.");
            else
                ConsoleHelper.PrintWarning("Wrong code - continuing as client.");
        }

        ConsoleHelper.WaitForKey();
    }

    private void ShowMenu()
    {
        Console.Clear();
        ConsoleHelper.PrintTitle("BOOK MANAGEMENT");
        Console.WriteLine($"Role: {_role}");
        Console.WriteLine($"Books in library: {_bookManager.Count}");
        Console.WriteLine();

        if (_role == UserRole.Admin)
        {
            Console.WriteLine("  1. Add a book");
            Console.WriteLine("  2. Add an e-book");
            Console.WriteLine("  3. Show all books");
            Console.WriteLine("  4. View book details");
            Console.WriteLine("  5. Edit a book");
            Console.WriteLine("  6. Remove a book");
            Console.WriteLine("  7. Search by title");
            Console.WriteLine("  8. Authors");
        }
        else
        {
            Console.WriteLine("  1. Show all books");
            Console.WriteLine("  2. View book details");
            Console.WriteLine("  3. Search by title");
            Console.WriteLine("  4. Authors");
        }

        Console.WriteLine("  0. Exit");
        Console.WriteLine();
    }

    /// <summary>Runs the admin menu choice. Returns false when the user exits.</summary>
    private bool HandleAdminChoice(int choice)
    {
        switch (choice)
        {
            case 1: AddBook(); break;
            case 2: AddEBook(); break;
            case 3: ShowAllBooks(); break;
            case 4: ShowBookDetails(); break;
            case 5: EditBook(); break;
            case 6: RemoveBook(); break;
            case 7: SearchBooks(); break;
            case 8: AuthorsMenu(); break;
            case 0: return false;
        }

        return true;
    }

    /// <summary>Runs the client menu choice. Returns false when the user exits.</summary>
    private bool HandleClientChoice(int choice)
    {
        switch (choice)
        {
            case 1: ShowAllBooks(); break;
            case 2: ShowBookDetails(); break;
            case 3: SearchBooks(); break;
            case 4: AuthorsMenu(); break;
            case 0: return false;
        }

        return true;
    }

    /// <summary>Menu option 1.</summary>
    private void AddBook()
    {
        ConsoleHelper.PrintTitle("Add a book");

        string title = ConsoleHelper.ReadValidatedText("Title: ", InputValidator.ValidateTitle);
        string author = ConsoleHelper.ReadValidatedText("Author: ", InputValidator.ValidateAuthor);
        int year = ConsoleHelper.ReadValidatedYear("Publication year: ");
        Genre genre = ConsoleHelper.ReadGenre();
        int pageCount = ConsoleHelper.ReadValidatedPageCount("Page count: ");
        string description = ConsoleHelper.ReadValidatedText(
            "Description (optional): ",
            InputValidator.ValidateDescription);

        TryAdd(new Book(title, author, year, genre, pageCount, description));
    }

    /// <summary>Menu option 2.</summary>
    private void AddEBook()
    {
        ConsoleHelper.PrintTitle("Add an e-book");

        string title = ConsoleHelper.ReadValidatedText("Title: ", InputValidator.ValidateTitle);
        string author = ConsoleHelper.ReadValidatedText("Author: ", InputValidator.ValidateAuthor);
        int year = ConsoleHelper.ReadValidatedYear("Publication year: ");
        Genre genre = ConsoleHelper.ReadGenre();
        int pageCount = ConsoleHelper.ReadValidatedPageCount("Page count: ");
        string description = ConsoleHelper.ReadValidatedText(
            "Description (optional): ",
            InputValidator.ValidateDescription);
        double size = ConsoleHelper.ReadValidatedFileSize("File size in MB: ");
        EBookFormat format = ConsoleHelper.ReadEBookFormat();

        TryAdd(new EBook(title, author, year, genre, pageCount, description, size, format));
    }

    /// <summary>Adds the book and tells the user what happened.</summary>
    private void TryAdd(Book book)
    {
        if (_bookManager.AddBook(book))
            ConsoleHelper.PrintSuccess($"Added: {book.GetDetails()}");
        else
            ConsoleHelper.PrintWarning("This book is already in the list.");
    }

    /// <summary>Menu option 3.</summary>
    private void ShowAllBooks()
    {
        ConsoleHelper.PrintTitle("All books");
        ConsoleHelper.PrintBooks(_bookManager.GetAllBooks());
    }

    /// <summary>Menu option 4: shows the full information of one book.</summary>
    private void ShowBookDetails()
    {
        ConsoleHelper.PrintTitle("View book details");

        var books = _bookManager.GetAllBooks();

        if (books.Count == 0)
        {
            ConsoleHelper.PrintWarning("No books yet - add one first.");
            return;
        }

        ConsoleHelper.PrintBooks(books);
        Console.WriteLine();

        int number = ConsoleHelper.ReadNumberInRange(
            $"Number of the book (1-{books.Count}): ", 1, books.Count);

        Book book = books[number - 1];

        Console.WriteLine();
        ConsoleHelper.PrintBookDetails(book);
    }

    /// <summary>Menu option 5: edits an existing book.</summary>
    private void EditBook()
    {
        ConsoleHelper.PrintTitle("Edit a book");

        var books = _bookManager.GetAllBooks();

        if (books.Count == 0)
        {
            ConsoleHelper.PrintWarning("No books yet - add one first.");
            return;
        }

        ConsoleHelper.PrintBooks(books);
        Console.WriteLine();

        int number = ConsoleHelper.ReadNumberInRange(
            $"Number of the book to edit (1-{books.Count}): ", 1, books.Count);

        Book oldBook = books[number - 1];

        Console.WriteLine();
        ConsoleHelper.PrintInfo("Press Enter to keep the current value.");
        Console.WriteLine();

        string title = ConsoleHelper.ReadValidatedTextOrDefault(
            "Title", oldBook.Title, InputValidator.ValidateTitle);

        string author = ConsoleHelper.ReadValidatedTextOrDefault(
            "Author", oldBook.Author, InputValidator.ValidateAuthor);

        int year = ConsoleHelper.ReadValidatedYearOrDefault(
            "Publication year", oldBook.PublicationYear);

        Genre genre = ConsoleHelper.ReadGenre(oldBook.Genre);

        int pageCount = ConsoleHelper.ReadValidatedPageCountOrDefault(
            "Page count", oldBook.PageCount);

        string description = ConsoleHelper.ReadDescriptionOrDefault(
            "Description", oldBook.Description);

        Book newBook;

        if (oldBook is EBook oldEBook)
        {
            double fileSize = ConsoleHelper.ReadValidatedFileSizeOrDefault(
                "File size in MB", oldEBook.FileSizeMb);

            EBookFormat format = ConsoleHelper.ReadEBookFormat(oldEBook.Format);

            newBook = new EBook(
                title, author, year, genre, pageCount, description, fileSize, format);
        }
        else
        {
            newBook = new Book(
                title, author, year, genre, pageCount, description);
        }

        if (_bookManager.ReplaceBook(oldBook, newBook))
            ConsoleHelper.PrintSuccess("Book updated.");
        else
            ConsoleHelper.PrintWarning(
                "Could not update: another book with the same title, author and year already exists.");
    }

    /// <summary>Menu option 7.</summary>
    private void SearchBooks()
    {
        ConsoleHelper.PrintTitle("Search by title");

        string text = ConsoleHelper.ReadValidatedText(
            "Enter (part of) the title: ",
            InputValidator.ValidateSearchText);

        var results = _bookManager.SearchByTitle(text);
        Console.WriteLine();

        if (results.Count == 0)
            ConsoleHelper.PrintWarning($"No books found for \"{text}\".");
        else
            ConsoleHelper.PrintBooks(results);
    }

    /// <summary>Menu option 6.</summary>
    private void RemoveBook()
    {
        ConsoleHelper.PrintTitle("Remove a book");

        var books = _bookManager.GetAllBooks();

        if (books.Count == 0)
        {
            ConsoleHelper.PrintWarning("The list is empty - nothing to remove.");
            return;
        }

        ConsoleHelper.PrintBooks(books);
        Console.WriteLine();

        int number = ConsoleHelper.ReadNumberInRange($"Number of the book to remove (1-{books.Count}): ", 1, books.Count);
        Book selected = books[number - 1];

        if (!ConsoleHelper.ReadYesNo($"Remove {selected.GetDetails()}?"))
        {
            ConsoleHelper.PrintInfo("Cancelled.");
            return;
        }

        if (_bookManager.RemoveBook(selected))
            ConsoleHelper.PrintSuccess("Book removed.");
    }

    /// <summary>Menu option 8: everything about authors.</summary>
    private void AuthorsMenu()
    {
        bool back = false;

        while (!back)
        {
            Console.Clear();
            ConsoleHelper.PrintTitle("AUTHORS");
            Console.WriteLine("  1. Show all authors");
            Console.WriteLine("  2. Show books by an author");
            Console.WriteLine("  3. Search by author");
            Console.WriteLine("  0. Back");
            Console.WriteLine();

            int choice = ConsoleHelper.ReadNumberInRange("Choose an option: ", 0, 3);
            Console.WriteLine();

            switch (choice)
            {
                case 1: ShowAllAuthors(); break;
                case 2: ShowBooksByAuthor(); break;
                case 3: SearchByAuthor(); break;
                case 0: back = true; break;
            }

            if (!back)
                ConsoleHelper.WaitForKey();
        }
    }

    /// <summary>Shows every author and how many books they have.</summary>
    private void ShowAllAuthors()
    {
        ConsoleHelper.PrintTitle("All authors");
        ConsoleHelper.PrintAuthors(_bookManager.GetAuthors());
    }

    /// <summary>Lets the user pick an author and shows all of their books.</summary>
    private void ShowBooksByAuthor()
    {
        ConsoleHelper.PrintTitle("Books by an author");

        var authors = _bookManager.GetAuthors();

        if (authors.Count == 0)
        {
            ConsoleHelper.PrintWarning("No authors yet - add a book first.");
            return;
        }

        ConsoleHelper.PrintAuthors(authors);
        Console.WriteLine();

        int number = ConsoleHelper.ReadNumberInRange(
            $"Number of the author (1-{authors.Count}): ", 1, authors.Count);

        AuthorSummary selected = authors[number - 1];
        var books = _bookManager.GetBooksByAuthor(selected.Name);

        Console.WriteLine();
        ConsoleHelper.PrintTitle($"Books by {selected.Name}");
        ConsoleHelper.PrintBooks(books);
    }

    /// <summary>Searches for books by part of the author's name.</summary>
    private void SearchByAuthor()
    {
        ConsoleHelper.PrintTitle("Search by author");

        string text = ConsoleHelper.ReadValidatedText(
            "Enter (part of) the author name: ",
            InputValidator.ValidateSearchText);

        var results = _bookManager.SearchByAuthor(text);
        Console.WriteLine();

        if (results.Count == 0)
            ConsoleHelper.PrintWarning($"No books found for author \"{text}\".");
        else
            ConsoleHelper.PrintBooks(results);
    }
}
