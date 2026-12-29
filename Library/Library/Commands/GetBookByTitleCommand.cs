namespace Library.Commands;

public sealed class GetBookByTitleCommand : ICommand
{
    
    private readonly LibraryService _library;
    
    public GetBookByTitleCommand (LibraryService library) => _library = library;

    public void Execute()
    {
        ConsoleHelper.ClearConsole();
        
        var title = ConsoleHelper.ReadString("Title: ");
        Book? book = _library.GetBookByTitle(title);
        
        ConsoleHelper.PrintBookInfo(book);
        ConsoleHelper.PressAnyKeyToContinue();
    }
}