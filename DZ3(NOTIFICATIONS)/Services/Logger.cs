using DZ3_NOTIFICATIONS.Interfaces;
using System;
using System.IO;

namespace DZ3_NOTIFICATIONS.Services
{
    public class Logger : ILogger
    {
        private readonly string filePath = "logs.txt";

        public void Log(string message)
        {
            string text = $"[{DateTime.Now:dd.MM HH:mm}] [INFO] {message}";
            File.AppendAllText(filePath, text + Environment.NewLine);
        }

        public void Error(string message)
        {
            string text = $"[{DateTime.Now:dd.MM HH:mm}] [ERROR] {message}";
            File.AppendAllText(filePath, text + Environment.NewLine);
        }
    }
}
