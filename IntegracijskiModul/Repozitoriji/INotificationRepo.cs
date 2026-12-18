using IntegracijskiModul.BLModels;

namespace IntegracijskiModul.Repozitoriji
{
    public interface INotificationRepo
    {
        IEnumerable<BLNotification> GetAllNotifications();
        BLNotification GetNotificationById(int idN);
        BLNotification AddNotification(BLNotification ntf);
        BLNotification EditNotification(int idN, BLNotification ntf);
        void DeleteNotification(int idN);
    }
}
