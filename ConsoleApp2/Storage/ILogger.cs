namespace ConsoleApp2.Storage;

public interface ILogger
{
    Task LogAsync(string message);
}