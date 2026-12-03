using System.Text.Encodings.Web;
using System.Text.Json;
using BookManagement.Models;

namespace BookManagement.Storage;

/// <summary>
/// Saves and loads books from Data/books.json, so the list is still there
/// the next time the program is started.
///
/// The Data folder lives next to BookManagement.csproj (the project root),
/// not inside bin. That makes the file easy to find.
/// </summary>
public class JsonBookStorage : IBookStorage
{
    private readonly string _filePath;

    // Makes the JSON file readable and keeps letters from other languages  readable.
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>Creates a storage that uses Data/books.json.</summary>
    public JsonBookStorage()
    {
        string dataFolder = FindDataFolder();

        // Create the folder if it does not exist yet.
        Directory.CreateDirectory(dataFolder);

        _filePath = Path.Combine(dataFolder, "books.json");
    }

    /// <inheritdoc />
    public List<Book> Load()
    {
        // First run: the file does not exist yet, so start with an empty list.
        if (!File.Exists(_filePath))
            return new List<Book>();

        try
        {
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Book>>(json, Options) ?? new List<Book>();
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException)
        {
            // The file is damaged or contains invalid books.
            // Start with an empty list instead of crashing the whole program.
            return new List<Book>();
        }
    }

    /// <inheritdoc />
    public void Save(IEnumerable<Book> books)
    {
        string json = JsonSerializer.Serialize(books.ToList(), Options);
        File.WriteAllText(_filePath, json);
    }

    /// <summary>
    /// Finds the project root by walking up from the running program until
    /// BookManagement.csproj is found, then returns its Data folder.
    ///
    /// </summary>
    private static string FindDataFolder()
    {
        DirectoryInfo? folder = new DirectoryInfo(AppContext.BaseDirectory);

        while (folder != null)
        {
            string projectFile = Path.Combine(folder.FullName, "BookManagement.csproj");

            if (File.Exists(projectFile))
                return Path.Combine(folder.FullName, "Data");

            folder = folder.Parent;
        }

        // Fallback for a published build where the project file is not nearby.
        return Path.Combine(AppContext.BaseDirectory, "Data");
    }
}
