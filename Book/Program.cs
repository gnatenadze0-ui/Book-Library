using System.Text;
using BookManagement.Services;
using BookManagement.Storage;
using BookManagement.UI;

namespace BookManagement;

/// <summary>The entry point: this is where the program starts.</summary>
public static class Program
{
    /// <summary>Wires everything together and starts the menu.</summary>
    public static void Main()
    {
        // Needed so special characters (for example Georgian letters) can be typed and shown.
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        try
        {
            // Build the objects from the inside out:
            // storage -> manager -> menu
            //
            // JsonBookStorage finds the Data folder by itself,
            // so we do not have to write a file path here.
            IBookStorage storage = new JsonBookStorage();
            var bookManager = new BookManager(storage);
            var menu = new MenuController(bookManager);

            menu.Run();
        }
        catch (Exception ex)
        {

            ConsoleHelper.PrintError($"Something went wrong: {ex.Message}");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey(true);
        }
    }
}
