using System.Collections.Concurrent;
using System.Text;

namespace POS.Web.Logging;

/// <summary>Writes log lines to one file per day (pos-yyyyMMdd.log) and deletes files older than the retention.</summary>
public sealed class FileLoggerProvider : ILoggerProvider
{
    private readonly string _directory;
    private readonly int _retentionDays;
    private readonly BlockingCollection<string> _queue = new(boundedCapacity: 10_000);
    private readonly Thread _writer;
    private DateOnly _lastCleanup;

    public FileLoggerProvider(string directory, int retentionDays)
    {
        _directory = directory;
        _retentionDays = Math.Max(1, retentionDays);
        Directory.CreateDirectory(directory);
        _writer = new Thread(WriteLoop) { IsBackground = true, Name = "pos-file-logger" };
        _writer.Start();
    }

    public ILogger CreateLogger(string categoryName) => new FileLogger(categoryName, Enqueue);

    public void Dispose()
    {
        _queue.CompleteAdding();
        _writer.Join(TimeSpan.FromSeconds(3));
    }

    private void Enqueue(string line)
    {
        // Never block the request or throw because the disk is slow: drop the line when the queue is full.
        _queue.TryAdd(line);
    }

    private void WriteLoop()
    {
        foreach (var line in _queue.GetConsumingEnumerable())
        {
            try
            {
                var today = DateOnly.FromDateTime(DateTime.Now);
                File.AppendAllText(Path.Combine(_directory, $"pos-{today:yyyyMMdd}.log"), line + Environment.NewLine, Encoding.UTF8);
                if (_lastCleanup != today)
                {
                    _lastCleanup = today;
                    Cleanup();
                }
            }
            catch (IOException)
            {
                // A locked or full disk must not take the app down.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }

    private void Cleanup()
    {
        var limit = DateTime.Now.AddDays(-_retentionDays);
        foreach (var file in Directory.EnumerateFiles(_directory, "pos-*.log"))
        {
            if (File.GetLastWriteTime(file) < limit)
            {
                File.Delete(file);
            }
        }
    }

    private sealed class FileLogger(string category, Action<string> write) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            var text = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{logLevel,-11}] {category}: {formatter(state, exception)}";
            if (exception is not null)
            {
                text += Environment.NewLine + exception;
            }

            write(text);
        }
    }
}
