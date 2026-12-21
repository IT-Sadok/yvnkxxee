using ConsoleApp2.Services;

namespace ConsoleApp2.Commands;

public sealed class SimulateTitleUpdatesCommand : ICommand
{
    private readonly BooksService _booksService;
    
    public SimulateTitleUpdatesCommand(BooksService booksService) => _booksService = booksService;

    public async Task ExecuteAsync()
    {
        ConsoleUi.ClearConsole();
        
        var tasks = new List<Task>();

        for (int i = 0; i < 100; i++)
        {
            var id = Random.Shared.Next(1, 100 + 1);
            var title = $"New title {Random.Shared.Next(1, 100 + 1)}";
            
            tasks.Add(_booksService.ChangeBookTitleAsync(id, title));
        }
        
        await Task.WhenAll(tasks);
        
        ConsoleUi.PressAnyKeyToContinue();
    }
    
}