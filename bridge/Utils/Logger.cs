using System.Collections.Concurrent;
using System.Text;
using SQLite;
using TL;

namespace LunaBot.Bridge.Tools;

public class Logger {
    private string? _logFile;
    private int _logLevel;
    private ConcurrentQueue<string> _logs;

    public Logger(CancellationToken cts, string? logFile = null, int logLevel = 1) {
        _logFile = logFile;
        _logLevel = logLevel;
        _logs = new();

        RunLogSaver(cts);
    }

    public async void Debug(string message) {
        if (_logLevel == 1)
            await WriteLine(message, "DEBUG", ConsoleColor.Yellow);
        return;
    }

    public async void Info(string message) {
        if (_logLevel <= 2)
            await WriteLine(message, "INFO", ConsoleColor.Cyan);
        return;
    }

    public async void Error(string message, Exception? exception = null) => await WriteLine(message, "ERROR", ConsoleColor.Red, exception);

    private void RunLogSaver(CancellationToken cts) {
        Thread thread = new Thread(async () => {
            Info("Logging to " + _logFile);
            while (!cts.IsCancellationRequested) {
                List<string> writeContent = new();

                if (_logs.Count >= 5) {
                    while (_logs.TryDequeue(out string log) && writeContent.Count < _logs.Count)
                        writeContent.Add(log);

                    await using FileStream logFileStream = new FileStream(_logFile!, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite, 4096, FileOptions.Asynchronous);
                    logFileStream.Seek(0, SeekOrigin.End);

                    byte[] bytes = Encoding.UTF8.GetBytes(string.Join("\n", writeContent) + Environment.NewLine);
                    await logFileStream.WriteAsync(bytes, 0, bytes.Length);
                    await logFileStream.FlushAsync();
                }
                await Task.Delay(1000);
            }
        }) { IsBackground = true, Name = "LunaBot.Logger" };
        thread.Start();
    }
    private Task WriteLine(string message, string logType, ConsoleColor color, Exception? exception = null) {
        if (Console.ForegroundColor != color)
            Console.ForegroundColor = color;

        string exceptionContent = exception != null ?
                                ": " + exception.Message + ". Stack trace: " + exception.StackTrace :
                                "";
        string writeContent = $"[{DateTime.UtcNow.ToString(CoreData.DateTimeFormat.Key, CoreData.DateTimeFormat.Value)}][{Thread.CurrentThread.Name}][{logType}]: {message}{exceptionContent}";

        if (_logFile != null)
            _logs.Enqueue(writeContent);

        Console.WriteLine(writeContent);
        return Task.CompletedTask;
    }
}