namespace Library;

public interface IBookRepository
{
    bool AddBook(Book book);
    bool DeleteBook(string code); 
    Book? GetBookByAuthor(string author); 
    Book? GetBookByTitle(string title); 
    IReadOnlyDictionary<string, Book> GetAllBooks(); 
    bool GiveBook(string code);
    bool ReturnBook(string code);
    void SaveChanges();
}