using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace CADShark.CADSync;

internal static class SmokeFileLogger
{
    private static readonly object Gate = new object();
    private static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CADShark", "CADSync", "Logs", "CadSyncAddIn-smoke.log");

    public static void Info(string message) => Write("INFO", message, null);
    public static void Warn(string message) => Write("WARN", message, null);
    public static void Error(string message, Exception exception) => Write("ERROR", message, exception);

    private static void Write(string level, string message, Exception exception)
    {
        try
        {
            var suffix = exception == null ? string.Empty : " | " + FormatExceptionChain(exception);
            var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] [PID:{Process.GetCurrentProcess().Id}] [TID:{Thread.CurrentThread.ManagedThreadId}] {message}{suffix}{Environment.NewLine}";
            lock (Gate)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LogPath));
                using var writer = new StreamWriter(LogPath, true);
                writer.Write(line);
                writer.Flush();
            }
        }
        catch
        {
        }
    }

    private static string FormatExceptionChain(Exception exception)
    {
        var parts = new System.Collections.Generic.List<string>();
        for (var current = exception; current != null; current = current.InnerException)
            parts.Add($"{current.GetType().FullName} | {current.Message} | {current.StackTrace}");
        return string.Join(" | InnerException: ", parts);
    }
}
