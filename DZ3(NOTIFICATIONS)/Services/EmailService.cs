using DZ3_NOTIFICATIONS.Interfaces;
using System;

namespace DZ3_NOTIFICATIONS.Services
{
    public class EmailService : INotificationService
    {
        private readonly ILogger logger;

        public string Name => "Email";

        public EmailService(ILogger logger)
        {
            this.logger = logger;
        }

        public void Send(string message)
        {
            logger.Log($"Email: отправляем: {message}");

            Random random = new Random();

            if (random.Next(0, 5) == 1)
            {
                throw new Exception("Ошибка Email сервиса");
            }

            logger.Log("Email: отправлено");
        }
    }
}