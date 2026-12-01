namespace Library.Commands;

public sealed class ReturnBookCommand : ICommand
{
    private readonly LibraryService _library;
    
    public ReturnBookCommand (LibraryService library) => _library = library;

    public void Execute()
    {
        ConsoleHelper.ClearConsole();
        
        var code = ConsoleHelper.ReadString("Code: ");
    
        Console.WriteLine(_library.ReturnBook(code) 
            ? "Book successfully returned" 
            : "Book not returned.");
        
        ConsoleHelper.PressAnyKeyToContinue();
        
    }
}