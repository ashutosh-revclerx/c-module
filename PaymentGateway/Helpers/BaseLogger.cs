using System;
using System.IO;

namespace PaymentGateway.Helpers
{
    public abstract class BaseLogger
    {
        protected static void LogError(string action, string exceptionMessage)
        {
            try
            {
                string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                if (!Directory.Exists(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }

                string logFilePath = Path.Combine(logDirectory, "error_logs.txt");
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR during '{action}': {exceptionMessage}{Environment.NewLine}";

                File.AppendAllText(logFilePath, logMessage);
            }
            catch
            {
                // Fail silently so logging errors don't crash the application
            }
        }
    }
}