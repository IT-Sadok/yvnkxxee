using System.Text.Json.Serialization;

namespace ConsoleApp2.Models;

public sealed class Book
{    
    public int Id { get; }
    public string Title { get; private set; }
    public string Author { get; private set; }

    
    [JsonInclude]
    public int Counter { get; private set; } = 0;
    private readonly object _lock = new();

    public Book(string title, string author, int id)
    {
        Id = id <= 0
            ? throw new ArgumentOutOfRangeException(nameof(id), id, $"{nameof(id)} must be greater than 0.")
            : id;
        
        Title = string.IsNullOrWhiteSpace(title) 
            ? throw new ArgumentException("Title is null or empty.", nameof(title)) 
            : title;
        
        Author = string.IsNullOrWhiteSpace(author)
            ? throw new ArgumentException("Author is null or empty.", nameof(author))
            : author;
    }
    
    public void ChangeTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is null or empty.", nameof(title));
        
        lock (_lock)
        {
            Title = title;
            Counter++;
        }
    }
    
    public void ChangeAuthor(string author)
    {
        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("Author is null or empty.", nameof(author));
        
        lock (_lock)
        {
            Author = author;
            Counter++;
        }
    }
    
    public string GetBookInformation()
    {
        lock (_lock)
        {
            return $"Title: {Title},  Author: {Author}, Id: {Id}. Count of changes: {Counter}";
        }
    }
    
}