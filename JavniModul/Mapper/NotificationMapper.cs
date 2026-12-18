using IntegracijskiModul.BLModels;
using JavniModul.ViewModel;

namespace IntegracijskiModul.Mapper
{
    public static class NotificationMapper
    {
        // Iz VMmodela u BL model
        public static IEnumerable<BLNotification> FromVMModelToBLModel(IEnumerable<VMNotification> mn)
            => (IEnumerable<BLNotification>)mn.Select(n => FromVMModelToBLModel(n));

        private static object FromVMModelToBLModel(VMNotification n)
        {
            return new BLNotification
            {
                Id = n.Id,
                ReceiverEmail = n.ReceiverEmail,
                Subject = n.Subject,
                Body = n.Body,
                CreatedAt = n.CreatedAt,
                SentAt = (DateTime)n.SentAt
            };
        }

        // obrnuto
        public static IEnumerable<VMNotification> FromBLModelToVMModel(IEnumerable<BLNotification> bln)
            => (IEnumerable<VMNotification>)bln.Select(n => FromBLModelToVMModel(n));

        private static object FromBLModelToVMModel(BLNotification n)
        {
            return new VMNotification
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
