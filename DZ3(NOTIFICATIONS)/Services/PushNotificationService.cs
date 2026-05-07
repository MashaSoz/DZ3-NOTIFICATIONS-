using DZ3_NOTIFICATIONS.Interfaces;

namespace DZ3_NOTIFICATIONS.Services
{
    public class PushNotificationService : INotificationService
    {
        private readonly ILogger logger;

        public string Name => "Push";

        public PushNotificationService(ILogger logger)
        {
            this.logger = logger;
        }

        public void Send(string message)
        {
            logger.Log($"Push: отправляем: {message}");
            logger.Log("Push: отправлено");
        }
    }
}