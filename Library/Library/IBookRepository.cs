namespace Library;

public interface IBookRepository
{
    bool AddBook(Book book);
    bool DeleteBook(string code); 

    bool GiveBook(string code);
    bool ReturnBook(string code);
    void SaveChanges();
}