namespace BookManagement.Models;

/// <summary>
/// Who is using the program.
///
/// Client: can only look at books (show, view details, search, authors).
/// Admin:  can also add, edit and remove books.
/// </summary>
public enum UserRole
{
    Client,
    Admin
}
