using ConsoleApp2.Models;
using ConsoleApp2.Repositories;

namespace ConsoleApp2.Services;

public sealed class BooksService
{
    private readonly IBookRepository  _bookRepository;
    
    public BooksService(IBookRepository bookRepository) => _bookRepository = bookRepository;
    
    public async Task AddBookAsync(Book book) =>  await _bookRepository.AddBookAsync(book);
    
    public Task<bool> ChangeBookTitleAsync(int id, string title) =>  _bookRepository.ChangeBookTitleAsync(id, title);
    
    public Task<bool> ChangeBookAuthorAsync(int id, string author) =>  _bookRepository.ChangeBookAuthorAsync(id, author);
    
    public Task<IReadOnlyDictionary<int, Book>> GetBooksAsync() => _bookRepository.GetBooksAsync();
}