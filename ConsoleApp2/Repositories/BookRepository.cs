using ConsoleApp2.Models;
using ConsoleApp2.Storage;

namespace ConsoleApp2.Repositories;

public sealed class BookRepository : IBookRepository, IDisposable
{
    private Dictionary<int, Book> _books = new();
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly IBookStorage  _dataFileWriterAsync;
    private readonly ILogger _logger;
    private bool _disposed;

    public BookRepository(IBookStorage dataFileWriterAsync, ILogger logger)
    {
        _dataFileWriterAsync = dataFileWriterAsync;
        _logger = logger;
    }

    public async Task AddBookAsync(Book book)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        ArgumentNullException.ThrowIfNull(book);
        
        await _semaphore.WaitAsync();
        try
        {
            if (_books.TryAdd(book.Id, book))
            { 
                await _dataFileWriterAsync.SaveAllAsync(_books);
                await _logger.LogAsync($"Book {book.Id} was successfully created. " +
                                       $"   [{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}]\n");
            }
        }
        finally
        {
            _semaphore.Release();
        }

    }

    public async Task<bool> ChangeBookTitleAsync(int id, string title)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is null or empty.", nameof(title));
        
        await _semaphore.WaitAsync();
        try
        {
            if (_books.TryGetValue(id, out Book? book))
            {
                var oldTitle = book.Title;
                book.ChangeTitle(title);
                
                await _dataFileWriterAsync.SaveAllAsync(_books);
                await _logger.LogAsync($"Book #{book.Id}: title changed '{oldTitle}' -> '{book.Title}' " +
                                       $"(edits: {book.Counter})  [{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}]\n");
                return true;
            }
        }
        finally
        {
            _semaphore.Release();
        }

        return false;
    }

    public async Task<bool> ChangeBookAuthorAsync(int id, string author)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        
        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("Author is null or empty.", nameof(author));

        await _semaphore.WaitAsync();
        try
        {
            if (_books.TryGetValue(id, out Book? book))
            {
                var oldAuthor = book.Author;
                book.ChangeAuthor(author);
                
                await _dataFileWriterAsync.SaveAllAsync(_books);
                await _logger.LogAsync($"Book #{book.Id}: author changed '{oldAuthor}' -> '{book.Author}' (edits: {book.Counter})\n");
                return true;
            }
        }
        finally
        {
            _semaphore.Release();
        }
        
        return false;
    }

    public async Task<IReadOnlyDictionary<int, Book>> GetBooksAsync()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    
        await _semaphore.WaitAsync();
        try
        {
            return new Dictionary<int, Book>(_books);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task LoadAsync()
    {
        _books = await _dataFileWriterAsync.LoadFromFileAsync();
    }
    
    public void Dispose()
    {
        if (_disposed)
            return;
        
        _semaphore.Dispose();
        _disposed = true;
    }
}