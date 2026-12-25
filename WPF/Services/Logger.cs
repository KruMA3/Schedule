using System.IO;

namespace WPF.Services
{
    /// <summary>
    /// Простой файловый логгер WPF-приложения.
    /// </summary>
    public static class Logger
    {
        private static readonly string LogDir =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
        private static readonly object Sync = new();

        /// <summary>
        /// Записывает информационное сообщение.
        /// </summary>
        public static void Info(string message) => Write("INFO", message);

        /// <summary>
        /// Записывает предупреждение.
        /// </summary>
        public static void Warn(string message) => Write("WARN", message);

        /// <summary>
        /// Записывает предупреждение с исключением.
        /// </summary>
        public static void Warn(string message, Exception? ex = null)
        {
            var text = ex == null
                ? message
                : $"{message} | {ex.GetType().Name}: {ex.Message}{Environment.NewLine}{ex.StackTrace}";
            Write("WARN", text);
        }

        /// <summary>
        /// Записывает сообщение об ошибке.
        /// </summary>
        public static void Error(string message) => Write("ERROR", message);

        /// <summary>
        /// Записывает сообщение об ошибке с исключением.
        /// </summary>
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
            catch
            {
            }
        }
    }
}