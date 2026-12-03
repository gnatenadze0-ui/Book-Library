namespace BookManagement.Models;

/// <summary>
/// A small summary of one author: the name and how many books they have.
/// This is not saved to JSON; BookManager builds it from the book list.
/// </summary>
public class AuthorSummary
{
    /// <summary>The author's name.</summary>
    public string Name { get; }

    /// <summary>How many books this author has in the library.</summary>
    public int BookCount { get; private set; }

    /// <summary>Creates a summary for an author with one book.</summary>
    public AuthorSummary(string name)
    {
        Name = name;
        BookCount = 1;
    }

    /// <summary>Called when another book by the same author is found.</summary>
    public void AddBook()
    {
        BookCount++;
    }
}
