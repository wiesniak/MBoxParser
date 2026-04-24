namespace MBoxParser
{
    public interface ILogger
    {
        void LogInfo(string message);
        void LogError(string message);
    }

    public class ConsoleLogger : ILogger
    {
        public void LogInfo(string message)
        {
            Console.WriteLine($"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
        }

        public void LogError(string message)
        {
            Console.WriteLine($"[ERROR] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.ResetColor();
        }
    }

    public class FileLogger : ILogger
    {
        private readonly string _logPath;
        private readonly object _lockObject = new();

        public FileLogger(string logPath)
        {
            _logPath = logPath;
            Directory.CreateDirectory(Path.GetDirectoryName(_logPath) ?? ".");
        }

        public void LogInfo(string message)
        {
            Log($"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
        }

        public void LogError(string message)
        {
            Log($"[ERROR] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
        }

        private void Log(string message)
        {
            lock (_lockObject)
            {
                try
                {
                    File.AppendAllText(_logPath, message + Environment.NewLine);
                }
                catch
                {
                    // Silently fail if unable to write to log
                }
            }
        }
    }

    public class CompositeLogger : ILogger
    {
        private readonly ILogger[] _loggers;

        public CompositeLogger(params ILogger[] loggers)
        {
            _loggers = loggers;
        }

        public void LogInfo(string message)
        {
            foreach (var logger in _loggers)
            {
                logger.LogInfo(message);
            }
        }

        public void LogError(string message)
        {
            foreach (var logger in _loggers)
            {
                logger.LogError(message);
            }
        }
    }
}
