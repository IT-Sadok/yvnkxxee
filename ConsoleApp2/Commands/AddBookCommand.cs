using ConsoleApp2.Models;
using ConsoleApp2.Services;

namespace ConsoleApp2.Commands;

public sealed class AddBookCommand : ICommand
{
    private readonly BooksService _library;
    
    public AddBookCommand(BooksService library) => _library = library;

    public async Task ExecuteAsync()
    {
        ConsoleUi.ClearConsole();

        var id = ConsoleUi.ReadInt("Book code: ", 1, int.MaxValue);
        var title = ConsoleUi.ReadString("Title: ");
        var author = ConsoleUi.ReadString("Author: ");    
        
        await  _library.AddBookAsync(new Book(title,  author, id)); 
        
        ConsoleUi.PressAnyKeyToContinue();
    }
}