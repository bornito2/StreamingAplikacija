using IntegracijskiModul.BLModels;
using IntegracijskiModul.Repozitoriji;

namespace IntegracijskiModul.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepo _nrp;

        public NotificationService(INotificationRepo nrp)
        {
            _nrp = nrp;
        }

        public void NotificationSend(BLNotification n)
        {
            _nrp.AddNotification(n);
        }
    }
}
