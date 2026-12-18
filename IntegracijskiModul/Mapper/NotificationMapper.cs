using IntegracijskiModul.BLModels;
using IntegracijskiModul.Models;

namespace IntegracijskiModul.Mapper
{
    public static class NotificationMapper
    {
        // Iz modela u BL model
        public static IEnumerable<BLNotification> FromModelToBLModel(IEnumerable<Notification> mn)
            => mn.Select(n => FromModelToBLModel(n));

        private static BLNotification FromModelToBLModel(Notification n)
        {
            return new BLNotification
            {
                Id = n.Id,
                ReceiverEmail = n.ReceiverEmail,
                Subject = n.Subject,
                Body = n.Body,
                CreatedAt = n.CreatedAt,
                SentAt = n.SentAt
            };
        }

        // obrnuto
        public static IEnumerable<Notification> FromBLModelToModel(IEnumerable<BLNotification> bln)
            => bln.Select(n => FromBLModelToModel(n));

        private static Notification FromBLModelToModel(BLNotification n)
        {
            return new Notification
            {
                Id = n.Id,
                ReceiverEmail = n.ReceiverEmail,
                Subject = n.Subject,
                Body = n.Body,
                CreatedAt = n.CreatedAt,
                SentAt = n.SentAt
            };
        }
    }
}
