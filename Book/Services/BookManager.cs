using BookManagement.Models;
using BookManagement.Storage;

namespace BookManagement.Services;

/// <summary>
/// Manages the list of books: add, list, search and remove.
/// This class contains the "business logic" only - it never prints anything
/// and never reads from the keyboard. That is the job of the UI folder.
/// </summary>
public class BookManager
{
    /// <summary>The list itself. "private" = nobody outside this class can change it directly.</summary>
    private readonly List<Book> _books;

    private readonly IBookStorage _storage;

    /// <summary>
    /// Creates the manager and loads the saved books.
    /// The storage is passed in from outside ("dependency injection"), which makes it easy to swap.
    /// </summary>
    /// <param name="storage">Where books are loaded from and saved to.</param>
    public BookManager(IBookStorage storage)
    {
        _storage = storage;
        _books = _storage.Load();
    }

    /// <summary>How many books are in the list.</summary>
    public int Count => _books.Count;

    /// <summary>
    /// Returns all books as a read-only list, so callers can look but not change it.
    /// </summary>
    public IReadOnlyList<Book> GetAllBooks() => _books.AsReadOnly();

    /// <summary>
    /// Adds a book to the list.
    /// </summary>
    /// <param name="book">The book (or e-book) to add.</param>
    /// <returns><c>true</c> if added; <c>false</c> if the same book already exists.</returns>
    public bool AddBook(Book book)
    {
        ArgumentNullException.ThrowIfNull(book);

        // Check every saved book. If we find the same one, do not add it twice.
        foreach (Book existing in _books)
        {
            if (existing.IsSameAs(book))
                return false;
        }

        _books.Add(book);
        _storage.Save(_books);
        return true;
    }

    /// <summary>
    /// Finds books whose title contains the search text.
    /// The search ignores upper/lower case, so "hobbit" finds "The Hobbit".
    /// </summary>
    /// <param name="searchText">Part of (or the whole) title.</param>
    /// <returns>All matching books (empty list if none).</returns>
    public IReadOnlyList<Book> SearchByTitle(string searchText)
    {
        var results = new List<Book>();

        if (string.IsNullOrWhiteSpace(searchText))
            return results;

        string text = searchText.Trim();

        foreach (Book book in _books)
        {
            if (book.Title.Contains(text, StringComparison.OrdinalIgnoreCase))
                results.Add(book);
        }

        return results;
    }

    /// <summary>
    /// Builds a list of every author and how many books they have.
    /// Authors are compared without caring about upper/lower case.
    /// </summary>
    public IReadOnlyList<AuthorSummary> GetAuthors()
    {
        var authors = new List<AuthorSummary>();

        foreach (Book book in _books)
        {
            AuthorSummary? existing = null;

            // Look for the author we already found earlier.
            foreach (AuthorSummary author in authors)
            {
                if (string.Equals(author.Name, book.Author, StringComparison.OrdinalIgnoreCase))
                {
                    existing = author;
                    break;
                }
            }

            if (existing == null)
                authors.Add(new AuthorSummary(book.Author));
            else
                existing.AddBook();
        }

        // Show the authors in alphabetical order.
        authors.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));

        return authors;
    }

    /// <summary>
    /// Returns every book written by exactly this author (upper/lower case is ignored).
    /// </summary>
    public IReadOnlyList<Book> GetBooksByAuthor(string authorName)
    {
        var results = new List<Book>();

        if (string.IsNullOrWhiteSpace(authorName))
            return results;

        string name = authorName.Trim();

        foreach (Book book in _books)
        {
            if (string.Equals(book.Author, name, StringComparison.OrdinalIgnoreCase))
                results.Add(book);
        }

        return results;
    }

    /// <summary>
    /// Finds books whose author name contains the search text.
    /// For example, "tolkien" finds "J.R.R. Tolkien".
    /// </summary>
    public IReadOnlyList<Book> SearchByAuthor(string searchText)
    {
        var results = new List<Book>();

        if (string.IsNullOrWhiteSpace(searchText))
            return results;

        string text = searchText.Trim();

        foreach (Book book in _books)
        {
            if (book.Author.Contains(text, StringComparison.OrdinalIgnoreCase))
                results.Add(book);
        }

        return results;
    }

    /// <summary>
    /// Replaces an old book with an edited copy.
    /// Returns false if the old book is not found, or if the new book
    /// would be a duplicate of another book.
    /// </summary>
    public bool ReplaceBook(Book oldBook, Book newBook)
    {
        ArgumentNullException.ThrowIfNull(oldBook);
        ArgumentNullException.ThrowIfNull(newBook);

        int index = _books.IndexOf(oldBook);

        if (index == -1)
            return false;

        // The edited book may not become a duplicate of a different book.
        for (int i = 0; i < _books.Count; i++)
        {
            if (i != index && _books[i].IsSameAs(newBook))
                return false;
        }

        _books[index] = newBook;
        _storage.Save(_books);
        return true;
    }

    /// <summary>Removes a book from the list.</summary>
    /// <param name="book">The book to remove.</param>
    /// <returns><c>true</c> if it was found and removed.</returns>
    public bool RemoveBook(Book book)
    {
        bool removed = _books.Remove(book);

        if (removed)
            _storage.Save(_books);

        return removed;
    }
}
