namespace Library;
using System.Text.Json.Serialization;

public sealed class Book
{
    public string Title { get; }
    public string Author { get; }
    public int Year { get; }
    public string Code { get; }
    
    [JsonInclude]
    public BookStatus Status { get; private set; }

    public Book(string title, string author, int year, string code)
    {
        Title = string.IsNullOrWhiteSpace(title) 
            ? throw new ArgumentException("Argument can't be null or whitespace.", nameof(title)) 
            : title;
        
        Author = string.IsNullOrWhiteSpace(author) 
            ?  throw new ArgumentException("Argument can't be null or whitespace.", nameof(author)) 
            : author;

        Year = year <= 0 
            ? throw new ArgumentOutOfRangeException(nameof(year), "Argument can't be less than zero.") 
            : year;

        Code = string.IsNullOrWhiteSpace(code)
            ? throw new ArgumentException("Argument can't be null or whitespace.", nameof(code))
            : code;

        Status = BookStatus.Available;
    }

    public bool GiveBook()
    {
        if (Status == BookStatus.Issued) return false;

        Status = BookStatus.Issued;
        return true;
    }

    public bool ReturnBook()
    {
        if(Status == BookStatus.Available) return false;

        Status = BookStatus.Available;
        return true;
    }
    
}