using IntegracijskiModul.BLModels;

namespace IntegracijskiModul.Repozitoriji
{
    public interface IUserRepo
    {
        BLUser GetUserById(int id);
        BLUser GetByUsername(string username);
        BLUser GetConfirmedUser(string username, string password);
        BLUser GetAuthenticatedUser(string username, string password);
        IEnumerable<BLUser> GetAllUsers();

        BLUser CreateUser(string userName, string firstName, string lastName, string email, string password, int countryId);
        BLUser EditUser(int id, BLUser user);
        void DeleteUser(int id);
        void SoftDeleteUser(int id);

        void ChangePassword(string username, string newPassword);
        void ConfirmEmail(string email, string securityToken);

        string GenerateJwtToken(string email);
    }
}
