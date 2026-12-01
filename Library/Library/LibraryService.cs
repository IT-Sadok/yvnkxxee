namespace Library;

public sealed class LibraryService
{
    private readonly IBookRepository _bookRepository;

    public LibraryService(IBookRepository bookRepository)
        => _bookRepository = bookRepository;
    
    
    public bool AddBook(string title, string author, int year, string code) 
        => _bookRepository.AddBook(new Book(title, author, year, code));  
    
    public bool DeleteBook(string code) =>  _bookRepository.DeleteBook(code);
    
    
    public Book? GetBookByAuthor(string author) => _bookRepository.GetBookByAuthor(author);

    public Book? GetBookByTitle(string title) => _bookRepository.GetBookByTitle(title);
    
    public IReadOnlyDictionary<string, Book> GetAllBooks() => _bookRepository.GetAllBooks();
    
    public bool GiveBook(string code) => _bookRepository.GiveBook(code);
    
    public bool ReturnBook(string code) => _bookRepository.ReturnBook(code);




}