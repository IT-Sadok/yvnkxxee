namespace Library.Commands;

public sealed class DeleteBookCommand : ICommand
{
    private readonly LibraryService _library;
    
    public DeleteBookCommand (LibraryService library) => _library = library;

    public void Execute()
    {
        ConsoleHelper.ClearConsole();
        
        var code = ConsoleHelper.ReadString("Code: ");
    
        var isSuccess = _library.DeleteBook(code);
        ConsoleHelper.PrintResult(isSuccess, "Book successfully deleted.", "Book not deleted.");
        
        ConsoleHelper.PressAnyKeyToContinue();
    }
}