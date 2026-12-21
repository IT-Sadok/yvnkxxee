using System.Text.Json;
using ConsoleApp2.Models;

namespace ConsoleApp2.Storage;

public sealed class DataFileWriter : IBookStorage, IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
        
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly string _filePath;
    private bool _disposed;

    public DataFileWriter(string fileName, string folderName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is null or empty.", nameof(fileName));
        
        if (string.IsNullOrWhiteSpace(folderName))
            throw new ArgumentException("Folder name is null or empty.", nameof(folderName));
            
        Directory.CreateDirectory(folderName);
        _filePath = Path.Combine(folderName, fileName);
    }

    public async Task SaveAllAsync(Dictionary<int, Book> books)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(books);

        await _semaphore.WaitAsync();
        try
        {
            await using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, books, JsonOptions);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Dictionary<int, Book>> LoadFromFileAsync()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        
        await _semaphore.WaitAsync();
        try
        {
            if (!File.Exists(_filePath))
                return new();
            
            await using var stream = File.OpenRead(_filePath);
            if (stream.Length == 0)
                return new();

            return await JsonSerializer.DeserializeAsync<Dictionary<int, Book>>(stream) ?? new();
        }
        finally
        {
            _semaphore.Release();
        }
    }
    

    public void Dispose()
    {
        if(_disposed)
            return;
        
        _semaphore.Dispose();

        _disposed = true;
    }
}