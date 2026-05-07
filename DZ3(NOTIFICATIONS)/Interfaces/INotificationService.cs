namespace DZ3_NOTIFICATIONS.Interfaces
{
    public interface INotificationService
    {
        string Name { get; }
        void Send(string message);
    }
}