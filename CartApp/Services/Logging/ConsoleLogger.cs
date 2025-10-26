using System;

namespace CartApp.Services.Loggin
{
    public class ConsoleLogger : ILogger
    {
        public void Info(string logMessage)
        {
            Console.WriteLine($"INFO  [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] → {logMessage}");
        }

        public void Error(string logMessage)
        {
            Console.WriteLine($"ERROR [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] → {logMessage}");
        }
    }
}
