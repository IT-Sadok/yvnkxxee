using ConsoleApp2.Repositories;
using ConsoleApp2.Services;
using ConsoleApp2.Storage;
using ConsoleApp2.Commands;

try
{
    using var dataFileWriterAsync = new DataFileWriter("data.json", "Data");
    using var fileLoggerAsync = new FileLogger("log.txt", "Data");
    using var repository = new BookRepository(dataFileWriterAsync, fileLoggerAsync);
    await repository.LoadAsync();

    var booksService = new BooksService(repository);

    var commands = new Dictionary<int, ICommand>()
    {
        [1] = new AddBookCommand(booksService),
        [2] = new ViewAllBooksCommand(booksService),
        [3] = new ChangeTitleCommand(booksService),
        [4] = new ChangeAuthorCommand(booksService), 
        [5] = new SimulateLibraryFillCommand(booksService),
        [6] = new SimulateTitleUpdatesCommand(booksService),
        [7] = new SimulateAuthorUpdatesCommand(booksService)
    };
    
    
    bool isRunning = true;

    while (isRunning)
    {
        ConsoleUi.PrintMenu();

        var choice = ConsoleUi.ReadInt("Input: ", 0, 7);

        if (choice == 0)
            isRunning = false;

        if (commands.TryGetValue(choice, out var command))
            await command.ExecuteAsync();
    }
}
catch (ObjectDisposedException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
