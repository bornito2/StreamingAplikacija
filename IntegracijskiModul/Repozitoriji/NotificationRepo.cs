using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Mapper;
using IntegracijskiModul.Models;

namespace IntegracijskiModul.Repozitoriji
{
    public class NotificationRepo : INotificationRepo
    {
        private readonly DatabaseContext _dbc;
        private readonly IMapper _mpr;

        public NotificationRepo(DatabaseContext dbc, IMapper mpr)
        {
            _dbc = dbc;
            _mpr = mpr;
        }

        // Dohvati po id-u
        public BLNotification GetNotificationById(int idN)
        {
            var dbn = _dbc.Notifications.FirstOrDefault(n => n.Id == idN);

            if (dbn == null)
            {
                throw new InvalidOperationException("Notifikacija nije pronadjena!");
            }

            //var bln = NotificationMapper.FromModelToBLModel((IEnumerable<Notification>)dbn);

            //return (BLNotification)bln;

            var bln = _mpr.Map<BLNotification>(dbn);

            return bln;
        }

        // Dohvati sve
        public IEnumerable<BLNotification> GetAllNotifications()
        {
            var dbn = _dbc.Notifications;

            //var bln = NotificationMapper.FromModelToBLModel(dbn);

            var bln = _mpr.Map<Notification>(dbn);

            return (IEnumerable<BLNotification>)bln;
        }

        // Dodaj novu
        public BLNotification AddNotification(BLNotification ntf)
        {
            //var dbn = NotificationMapper.FromBLModelToModel((IEnumerable<BLNotification>)n);

            var dbn = _mpr.Map<Notification>(ntf);

            _dbc.Notifications.Add(dbn);

            _dbc.SaveChanges();

            var bln = _mpr.Map<BLNotification>(dbn);

            return bln;
        }

        // Uredi
        public BLNotification EditNotification(int idN, BLNotification ntf)
        {
            var dbn = _dbc.Notifications.FirstOrDefault(n => n.Id == idN);

            if (dbn == null)
            {
                throw new InvalidOperationException($"Nije pronađena notifikacija za id:{idN}");
            }

            //dbn.ReceiverEmail = notification.Reciever;
            //dbn.Subject = notification.Subject;
            //dbn.CreatedAt = notification.Created;
            //dbn.SentAt = notification.Sent;
            //dbn.Body = notification.EmailBody;

            //var bln = NotificationMapper.FromModelToBLModel((IEnumerable<Notification>)dbn);

            //return (BLNotification)bln;

            _mpr.Map(ntf, dbn);

            _dbc.SaveChanges();

            var bln = _mpr.Map<BLNotification>(dbn);

            return bln;
        }

        // Obriši
        public void DeleteNotification(int idN)
        {
            var t = _dbc.Notifications.FirstOrDefault(n => n.Id == idN);

            if (t != null)
            {
                _dbc.Notifications.Remove(t);
                _dbc.SaveChanges();
            }
            else
            {
                throw new InvalidOperationException($"Nije pronađena notifikacija za id:{idN}");
            }
        }
    }
}
