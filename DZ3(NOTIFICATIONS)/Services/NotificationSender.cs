using DZ3_NOTIFICATIONS.Interfaces;

namespace DZ3_NOTIFICATIONS.Services
{
    public class NotificationSender
    {
        private readonly INotificationService service;

        public NotificationSender(INotificationService service)
        {
            this.service = service;
        }

        public void Send(string message)
        {
            service.Send(message);
        }
    }
}
