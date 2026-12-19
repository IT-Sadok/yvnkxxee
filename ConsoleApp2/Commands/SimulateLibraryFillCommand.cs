using ConsoleApp2.Models;
using ConsoleApp2.Services;

namespace ConsoleApp2.Commands;

public sealed class SimulateLibraryFillCommand : ICommand
{
    private readonly BooksService _booksService;
    
    public SimulateLibraryFillCommand(BooksService booksService) => _booksService = booksService;

    public async Task ExecuteAsync()
    {
        ConsoleUi.ClearConsole();
        
        var tasks = new List<Task>();

        for (int i = 1; i <= 100; i++)
        {
            int index = i;
            tasks.Add(_booksService.AddBookAsync(new Book($"Title #{index}", $"Author #{index}", index)));
        }
        
        await Task.WhenAll(tasks);
        
        ConsoleUi.PressAnyKeyToContinue();
    }
}