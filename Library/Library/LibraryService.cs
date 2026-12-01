namespace Library;

public sealed class LibraryService
{
    private readonly IBookRepository _bookRepository;
    private readonly IQueryRepository _queryRepository;

    public LibraryService(IBookRepository bookRepository, IQueryRepository queryRepository)
    {
        _bookRepository = bookRepository;
        _queryRepository =  queryRepository;
    } 
    
    public bool AddBook(string title, string author, int year, string code) 
        => _bookRepository.AddBook(new Book(title, author, year, code));  
    
    public bool DeleteBook(string code) =>  _bookRepository.DeleteBook(code);
    
    
    public Book? GetBookByAuthor(string author) => _queryRepository.GetBookByAuthor(author);

    public Book? GetBookByTitle(string title) => _queryRepository.GetBookByTitle(title);
    
    public IReadOnlyDictionary<string, Book> GetAllBooks() => _queryRepository.GetAllBooks();
    
    public bool GiveBook(string code) => _bookRepository.GiveBook(code);
    
    public bool ReturnBook(string code) => _bookRepository.ReturnBook(code);




}