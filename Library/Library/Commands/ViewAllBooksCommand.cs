namespace Library.Commands;

public sealed class ViewAllBooksCommand : ICommand
{
    private readonly LibraryService _library;
    
    public ViewAllBooksCommand (LibraryService library) => _library = library;

    public void Execute()
    {
        ConsoleHelper.ClearConsole();
        
        if(_library.GetAllBooks().Count == 0) 
            Console.WriteLine("Library is empty.");   
    
        foreach (var book in _library.GetAllBooks().Values)
            ConsoleHelper.PrintBookInfo(book);
        
        ConsoleHelper.PressAnyKeyToContinue();
    }
}