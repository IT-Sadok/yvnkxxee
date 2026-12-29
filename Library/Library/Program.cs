using Library;
using Library.Commands;

var repository = new JsonBookRepository("books.json", "data");
LibraryService library = new LibraryService(repository);

var commands = new Dictionary<int, ICommand>
{
    [1] = new AddBookCommand(library),
    [2] = new DeleteBookCommand(library),
    [3] = new GetBookByAuthorCommand(library),
    [4] = new GetBookByTitleCommand(library),
    [5] = new ViewAllBooksCommand(library),
    [6] = new IssueBookCommand(library),
    [7] = new ReturnBookCommand(library),
    
};

bool isRunning = true;

while (isRunning)
{
    ConsoleHelper.PrintMenu();
    
    var choice = ConsoleHelper.ReadInt("Input: ", 0, 7);

    if(choice == 0) 
        isRunning = false;

    try
    {
        if(commands.TryGetValue(choice, out var command))
            command.Execute();
    }
    catch (ArgumentOutOfRangeException e)
    {
        ConsoleHelper.PrintExeptionMessage(e.Message);
    }
    catch (ArgumentException e)
    {
        ConsoleHelper.PrintExeptionMessage(e.Message);
    }
    catch (NullReferenceException e)
    {
        ConsoleHelper.PrintExeptionMessage(e.Message);
    }
}
