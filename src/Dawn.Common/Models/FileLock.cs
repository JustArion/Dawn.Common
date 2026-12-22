using Polly;
using Polly.Retry;

namespace Dawn.Common.Models;

public sealed class FileLock : IAsyncDisposable
{
    private const int MAX_RETRIES = 3;
    private static readonly AsyncRetryPolicy<FileStream> _retryPolicy = Policy<FileStream>
        .Handle<IOException>()
        .WaitAndRetryAsync(MAX_RETRIES, _ => TimeSpan.FromMilliseconds(50));

    private readonly FileStream _fileLock;
    public StreamReader Reader { get; }

    public FileInfo TargetFile { get; }

    private FileLock(FileInfo filePath, FileStream fs)
    {
        if (!filePath.Exists)
            throw new FileNotFoundException(nameof(filePath));

        TargetFile = filePath;
        _fileLock = fs;
        Reader = new StreamReader(fs);
    }

    public static async ValueTask<Result<FileLock>> Aquire(FileInfo filePath)
    {
        filePath.Refresh();
        if (!filePath.Exists)
            return new FileNotFoundException(nameof(filePath));
        
        var fileLock = await _retryPolicy.ExecuteAsync(()=> Task.FromResult(File.Open(filePath.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)));

        return new FileLock(filePath, fileLock);
    }

    public async ValueTask DisposeAsync()
    {
        Reader.Dispose();
        await _fileLock.DisposeAsync();
    }
}