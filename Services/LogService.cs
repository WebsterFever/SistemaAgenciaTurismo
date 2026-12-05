using System.Collections.Concurrent;

namespace SistemaAgenciaTurismo.Services;

public sealed class LogService
{
    private readonly ConcurrentQueue<string> _logs = new();
    private readonly object _fileLock = new();
    private readonly string _filePath;
    private readonly Action<string> _logger;

    public LogService(IWebHostEnvironment environment)
    {
        _filePath = Path.Combine(environment.ContentRootPath, "Logs", "operacoes.txt");
        _logger = LogToConsole;
        _logger += LogToFile;
        _logger += LogToMemory;
    }

    public void Registrar(string mensagem)
    {
        _logger($"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz} | {mensagem}");
    }

    public IReadOnlyList<string> ObterLogs() => _logs.ToArray();

    public void LogToConsole(string mensagem) => Console.WriteLine(mensagem);

    public void LogToFile(string mensagem)
    {
        lock (_fileLock)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            File.AppendAllText(_filePath, mensagem + Environment.NewLine);
        }
    }

    public void LogToMemory(string mensagem) => _logs.Enqueue(mensagem);
}
