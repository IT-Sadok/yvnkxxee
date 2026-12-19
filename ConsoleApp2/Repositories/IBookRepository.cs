using ConsoleApp2.Models;

namespace ConsoleApp2.Repositories;

public interface IBookRepository
{
    Task AddBookAsync(Book book);
    Task<bool> ChangeBookTitleAsync(int id, string title);
    Task<bool> ChangeBookAuthorAsync(int id,  string author);
    Task<IReadOnlyDictionary<int, Book>> GetBooksAsync();
}