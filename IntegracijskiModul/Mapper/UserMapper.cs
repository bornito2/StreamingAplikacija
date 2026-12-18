using IntegracijskiModul.BLModels;
using IntegracijskiModul.Modeli;

namespace IntegracijskiModul.Mapper
{
    public static class UserMapper
    {
        // Iz modela u BL model
        public static IEnumerable<BLUser> FromModelToBLModel(IEnumerable<User> mu)
            => mu.Select(u => FromModelToBLModel(u));

        private static BLUser FromModelToBLModel(User u)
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
        public static IEnumerable<User> FromBLModelToModel(IEnumerable<BLUser> blu)
            => blu.Select(u => FromBLModelToModel(u));

        private static User FromBLModelToModel(BLUser u)
        {
            return new User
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
