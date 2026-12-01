namespace Library;

public interface IQueryRepository
{
    Book? GetBookByAuthor(string author); 
    Book? GetBookByTitle(string title); 
    IReadOnlyDictionary<string, Book> GetAllBooks(); 
}