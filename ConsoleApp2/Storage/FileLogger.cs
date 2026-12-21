namespace ConsoleApp2.Storage;

public sealed class FileLogger : ILogger, IDisposable
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly StreamWriter _writer;
    private bool _disposed;
    
    public FileLogger(string fileName, string folderName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is null or empty.", nameof(fileName));
        
        if (string.IsNullOrWhiteSpace(folderName))
            throw new ArgumentException("Folder name is null or empty.", nameof(folderName));
            
        Directory.CreateDirectory(folderName);
        _filePath = Path.Combine(folderName, fileName);
        _writer = new StreamWriter(_filePath, append:true);

        _writer.WriteLine($"--==Program is starting [{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}]==--");
    }

    public async Task LogAsync(string message)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        
        await _semaphore.WaitAsync();
        try
        {
            await _writer.WriteAsync($"{message}");
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        
        _writer.WriteLine($"--==Program is ending [{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}]==--");
        _writer.Dispose();
        _semaphore.Dispose();
        _disposed = true;
    }
}