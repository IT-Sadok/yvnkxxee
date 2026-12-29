namespace Library.Commands;

public sealed class AddBookCommand : ICommand  
{
    private readonly LibraryService _library;
    
    public AddBookCommand(LibraryService library) => _library = library;

    public void Execute()
    {
        ConsoleHelper.ClearConsole();
        
        var title = ConsoleHelper.ReadString("Title: ");
        var author = ConsoleHelper.ReadString("Author: ");
        var year = ConsoleHelper.ReadInt("Year: ", 1, DateTime.Now.Year);
        var code = ConsoleHelper.ReadString("Code: ");
        
        var isSuccess = _library.AddBook(title, author, year, code);
        ConsoleHelper.PrintResult(isSuccess, "Book added successfully.\n", "Book not added");
        
        ConsoleHelper.PressAnyKeyToContinue();
    }
}