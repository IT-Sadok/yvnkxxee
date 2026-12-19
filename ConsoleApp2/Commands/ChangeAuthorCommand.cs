using ConsoleApp2.Services;

namespace ConsoleApp2.Commands;

public sealed class ChangeAuthorCommand : ICommand
{
    private readonly BooksService _booksService;
    
    public  ChangeAuthorCommand(BooksService booksService) => _booksService = booksService;

    public async Task ExecuteAsync()
    {
        ConsoleUi.ClearConsole();
        
        var id = ConsoleUi.ReadInt("Book ID: ", 1, int.MaxValue);
        var author = ConsoleUi.ReadString("New Author: ");
        
        await _booksService.ChangeBookAuthorAsync(id, author);
        
        ConsoleUi.PressAnyKeyToContinue();
    }
}