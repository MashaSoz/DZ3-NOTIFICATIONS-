using DZ3_NOTIFICATIONS.Interfaces;

namespace DZ3_NOTIFICATIONS.Services
{
    public class SmsService : INotificationService
    {
        private readonly ILogger logger;

        public string Name => "SMS";

        public SmsService(ILogger logger)
        {
            this.logger = logger;
        }

        public void Send(string message)
        {
            logger.Log($"SMS: отправляем: {message}");
            logger.Log("SMS: отправлено");
        }
    }
}