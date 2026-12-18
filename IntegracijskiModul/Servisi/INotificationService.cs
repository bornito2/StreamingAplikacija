using IntegracijskiModul.BLModels;

namespace IntegracijskiModul.Services
{
    public interface INotificationService
    {
        void NotificationSend(BLNotification notification);
    }
}
