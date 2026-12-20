using ConsoleApp2.Services;

namespace ConsoleApp2.Commands;

public sealed class ViewAllBooksCommand : ICommand
{
    private readonly BooksService _booksService;
    
    public ViewAllBooksCommand(BooksService booksService) => _booksService = booksService;

    public async Task ExecuteAsync()
    {
        ConsoleUi.ClearConsole();

        var books = await _booksService.GetBooksAsync();
        
        if(books.Count == 0)
            ConsoleUi.EmptyLibraryError();

        foreach(var book in books.Values)
            ConsoleUi.PrintBookInfo(book);
        
        ConsoleUi.PressAnyKeyToContinue();
    }
}