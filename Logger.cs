using System;
using System.IO;
using System.Text;

namespace MorrisvilleIT
{
    /// <summary>
    /// Simple append-only logger writing to %APPDATA%\MorrisvilleIT\log.txt.
    /// Trims the file when it exceeds 500 KB. Never throws — logging must
    /// not crash the application.
    /// </summary>
    internal static class Logger
    {
        private static readonly string LogDirectory =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MorrisvilleIT");

        public static readonly string LogFilePath = Path.Combine(LogDirectory, "log.txt");

        private const long MaxLogBytes = 512 * 1024; // 500 KB

        public static void Info(string message)  => Write("INFO",  message);
        public static void Warn(string message)  => Write("WARN",  message);
        public static void Error(string message) => Write("ERROR", message);

        private static void Write(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(LogDirectory);

                if (File.Exists(LogFilePath) && new FileInfo(LogFilePath).Length > MaxLogBytes)
                    Trim();

                string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}{Environment.NewLine}";
                File.AppendAllText(LogFilePath, line, Encoding.UTF8);
            }
            catch
            {
                // Swallow — logging failures are non-fatal
            }
        }

        /// <summary>Keeps the second half of the log, discarding the oldest entries.</summary>
        private static void Trim()
        {
            try
            {
                string[] lines = File.ReadAllLines(LogFilePath, Encoding.UTF8);
                int keepFrom = lines.Length / 2;
                var kept = new string[lines.Length - keepFrom];
                Array.Copy(lines, keepFrom, kept, 0, kept.Length);
                File.WriteAllLines(LogFilePath, kept, Encoding.UTF8);
            }
            catch { }
        }
    }
}
