using System.Text.Json;

namespace Library;

public sealed class JsonBookRepository : IBookRepository, IQueryRepository
{
    private readonly Dictionary<string, Book> _books;
    private readonly string _filePath;
    
    public JsonBookRepository(string fileName, string folderName)
    {
        Directory.CreateDirectory(folderName);
        _filePath = Path.Combine(folderName, fileName);

        _books = LoadFromFile();
    }

    private void SaveToFile()
    {
        var option = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(_books, option);
        
        File.WriteAllText(_filePath, json);
    }

    private Dictionary<string, Book> LoadFromFile()
    {
        if (!File.Exists(_filePath))
            return new();
        
        return JsonSerializer.Deserialize<Dictionary<string, Book>>(File.ReadAllText(_filePath)) 
               ?? new();
    }
    
    public bool AddBook(Book book)
    {
        if (book is null) 
            throw new ArgumentNullException(nameof(book), "Book cannot be null.");
        
        if(!_books.TryAdd(book.Code, book))
            return false;
        
        SaveChanges();
        return true;
    }

    public bool DeleteBook(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Code can't null or empty.", nameof(code));

        if (!_books.Remove(code))
            return false;
        
        SaveChanges();
        return true;
    }
    
    public Book? GetBookByAuthor(string author)
    {
        if(string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("Author can't be null or empty.", nameof(author));
        
        return _books.Values.FirstOrDefault(b => b.Author.ToLower() == author.ToLower());
    }

    public Book? GetBookByTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title can't be null or empty.", nameof(title));
        
        return _books.Values.FirstOrDefault(b => b.Title.ToLower() == title.ToLower());
    }
    
    public IReadOnlyDictionary<string, Book> GetAllBooks() => _books;
    
    public bool GiveBook(string code)
    {
        if (_books.TryGetValue(code, out Book? book) && book.GiveBook())
        {
            SaveChanges();
            return true;
        }

        return false;
    }

    public bool ReturnBook(string code)
    {
        if (_books.TryGetValue(code, out Book? book) && book.ReturnBook())
        {
            SaveChanges();
            return true;
        }

        return false;
    }

    public void SaveChanges() => SaveToFile();
}