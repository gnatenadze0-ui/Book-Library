using System.Text.Json.Serialization;

namespace BookManagement.Models;

/// <summary>
/// The file formats an <see cref="EBook"/> can have.
/// An enum is a fixed list of allowed values - the user can't type nonsense here.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))] // saved as "Pdf" instead of 0 in the JSON file
public enum EBookFormat
{
    Pdf,
    Epub,
    Mobi
}
