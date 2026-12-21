using ConsoleApp2.Services;

namespace ConsoleApp2.Commands;

public sealed class ChangeTitleCommand :  ICommand
{
    private readonly BooksService _booksService;
    
    public ChangeTitleCommand(BooksService booksService) => _booksService = booksService;

    public async Task ExecuteAsync()
    {
        ConsoleUi.ClearConsole();
        
        var id = ConsoleUi.ReadInt("Book ID: ", 1, int.MaxValue);
        var title = ConsoleUi.ReadString("New title: ");
        
        await _booksService.ChangeBookTitleAsync(id, title);
        
        ConsoleUi.PressAnyKeyToContinue();
    }
    
}