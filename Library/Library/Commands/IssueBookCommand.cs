namespace Library.Commands;

public sealed class IssueBookCommand : ICommand
{
    private readonly LibraryService _library;
    
    public IssueBookCommand (LibraryService library) => _library = library;

    public void Execute()
    {
        ConsoleHelper.ClearConsole();
        
        var code = ConsoleHelper.ReadString("Code: ");
        
        Console.WriteLine(_library.GiveBook(code) 
            ? "Book successfully given" 
            : "Book not given.");
        
        ConsoleHelper.PressAnyKeyToContinue();
    }
}