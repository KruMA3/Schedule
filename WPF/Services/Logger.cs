using System.IO;

namespace WPF.Services
{
    public static class Logger
    {
        private static readonly string LogDir =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
        private static readonly object Sync = new();

        public static void Info(string message) => Write("INFO", message);
        public static void Warn(string message) => Write("WARN", message);

        public static void Warn(string message, Exception? ex = null)
        {
            var text = ex == null
                ? message
                : $"{message} | {ex.GetType().Name}: {ex.Message}{Environment.NewLine}{ex.StackTrace}";
            Write("WARN", text);
        }

        public static void Error(string message) => Write("ERROR", message);

        public static void Error(string message, Exception? ex = null)
        {
            var text = ex == null
                ? message
                : $"{message} | {ex.GetType().Name}: {ex.Message}{Environment.NewLine}{ex.StackTrace}";
            Write("ERROR", text);
        }

        private static void Write(string level, string message)
        {
            try
            {
                lock (Sync)
                {
                    Directory.CreateDirectory(LogDir);
                    var path = Path.Combine(LogDir, $"wpf-{DateTime.Now:yyyyMMdd}.log");
                    File.AppendAllText(path,
                        $"[{DateTime.Now:HH:mm:ss}] [{level}] {message}{Environment.NewLine}");
                }
            }
            catch { }
        }
    }
}