namespace DZ3_NOTIFICATIONS.Interfaces
{
    public interface ILogger
    {
        void Log(string message);
        void Error(string message);
    }
}