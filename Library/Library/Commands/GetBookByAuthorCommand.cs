namespace Library.Commands;

public sealed class GetBookByAuthorCommand : ICommand
{
    private readonly LibraryService _library;
    
    public GetBookByAuthorCommand (LibraryService library) => _library = library;

    public void Execute()
    {
        ConsoleHelper.ClearConsole();
        
        var author = ConsoleHelper.ReadString("Author: ");
        Book? book = _library.GetBookByAuthor(author);
        
        ConsoleHelper.PrintBookInfo(book);
        ConsoleHelper.PressAnyKeyToContinue();
    }
}