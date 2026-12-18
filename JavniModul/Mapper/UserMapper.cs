using IntegracijskiModul.BLModels;
using JavniModul.ViewModel;

namespace IntegracijskiModul.Mapper
{
    public static class UserMapper
    {
        // Iz VMmodela u BL model
        public static IEnumerable<BLUser> FromVMModelToBLModel(IEnumerable<VMUser> mu)
            => (IEnumerable<BLUser>)mu.Select(u => FromVMModelToBLModel(u));

        private static object FromVMModelToBLModel(VMUser u)
        {
            return new BLUser
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Username = u.Username,
                Email = u.Email,
                Phone = u.Phone,
                PwdHash = u.PwdHash,
                PwdSalt = u.PwdSalt,
                SecurityToken = u.SecurityToken,
                IsConfirmed = u.IsConfirmed,
                CreatedAt = u.CreatedAt,
                DeletedAt = u.DeletedAt,
                CountryOfResidenceId = u.CountryOfResidenceId
            };
        }

        // obrnuto
        public static IEnumerable<VMUser> FromBLModelToVMModel(IEnumerable<BLUser> blu)
            => (IEnumerable<VMUser>)blu.Select(u => FromBLModelToVMModel(u));

        private static object FromBLModelToVMModel(BLUser u)
        {
            return new VMUser
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Username = u.Username,
                Email = u.Email,
                Phone = u.Phone,
                PwdHash = u.PwdHash,
                PwdSalt = u.PwdSalt,
                SecurityToken = u.SecurityToken,
                IsConfirmed = u.IsConfirmed,
                CreatedAt = u.CreatedAt,
                DeletedAt = u.DeletedAt,
                CountryOfResidenceId = u.CountryOfResidenceId
            };
        }
    }
}
