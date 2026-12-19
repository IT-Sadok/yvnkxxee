using ConsoleApp2.Models;

namespace ConsoleApp2.Storage;

public interface IBookStorage
{
     Task SaveAllAsync(Dictionary<int, Book> books);
     Task<Dictionary<int, Book>> LoadFromFileAsync();
}