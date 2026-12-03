using BookManagement.Models;

namespace BookManagement.Storage;

/// <summary>
/// A "contract" (interface) that says WHAT a storage must do, without saying HOW.
/// BookManager only knows this interface, so we could later replace the JSON file
/// storage with a database without changing BookManager.
/// </summary>
public interface IBookStorage
{
    /// <summary>Loads all saved books.</summary>
    List<Book> Load();

    /// <summary>Saves the given books (replaces what was saved before).</summary>
    void Save(IEnumerable<Book> books);
}
