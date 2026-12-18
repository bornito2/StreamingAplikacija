using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Mapper;
using IntegracijskiModul.Modeli;
using IntegracijskiModul.Models;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace IntegracijskiModul.Repozitoriji
{
    public class UserRepo : IUserRepo
    {
        private readonly DatabaseContext _dbc;
        private readonly IMapper _mpr;
        private readonly IConfiguration _cnfg;
        private const string DEL = " ";

        public UserRepo(DatabaseContext dbc, IMapper mpr, IConfiguration cnfg)
        {
            _dbc = dbc;
            _mpr = mpr;
            _cnfg = cnfg;
        }

        // GET

        // Dohvati korisnika po id-u
        public BLUser GetUserById(int idUser)
        {
            var t = _dbc.Users.FirstOrDefault(x => x.Id == idUser);

            if (t == null)
            {
                throw new InvalidOperationException($"Nema korisnika za id:{idUser}");
            }

            //var blUser = UserMapper.FromModelToBLModel((IEnumerable<User>)t);

            //return (BLUser)blUser;

            var blu = _mpr.Map<BLUser>(t);

            return blu;
        }
        public BLUser GetByUsername(string unm)
        {
            // ime i prezime
            var nprt = unm.Split(DEL);
            var fn = nprt[0];
            var ln = nprt[1];

            var dbu = _dbc.Users.FirstOrDefault(x => x.FirstName == fn && x.LastName == ln);

            if (dbu == null)
            {
                throw new InvalidOperationException($"Nema korisnika pod imenom:{unm}");
            }

            var blu = _mpr.Map<BLUser>(dbu);

            return blu;
        }

        // Dohvati potvrđenog
        public BLUser GetConfirmedUser(string username, string password)
        {
            // korisničko ime
            var dbu = _dbc.Users.FirstOrDefault(x => x.Username == username && x.IsConfirmed == true);

            if (dbu == null)
            {
                throw new InvalidOperationException($"Nema korisnika {username}");
            }

            // lozinka
            var salt = Convert.FromBase64String(dbu.PwdSalt);

            var b64hash = CreateHash(password, salt);

            if (dbu.PwdHash != b64hash)
            {
                throw new InvalidOperationException($"Neispravna lozinka!");
            }

            //var blUser = UserMapper.FromModelToBLModel((IEnumerable<User>)dbUser);

            //return (BLUser)blUser;

            var blu = _mpr.Map<BLUser>(dbu);

            return blu;
        }

        // dohvati autentificiranog
        public BLUser GetAuthenticatedUser(string username, string password)
        {
            var dbu = _dbc.Users.FirstOrDefault(x => x.Username == username);

            if (dbu == null)
            {
                throw new InvalidOperationException($"Neispravno korisničko ime {username}");
            }

            var salt = Convert.FromBase64String(dbu.PwdSalt);
            var b64Hash = CreateHash(password, salt);

            if (dbu.PwdHash != b64Hash)
            {
                throw new InvalidOperationException($"Neispravna lozinka!");
            }

            var blu = _mpr.Map<BLUser>(dbu);

            return blu;
        }

        // Dohvati sve korisnike
        public IEnumerable<BLUser> GetAllUsers()
        {
            var dbu = _dbc.Users;

            //var blu = UserMapper.FromModelToBLModel(dbUsers);

            var blu = _mpr.Map<IEnumerable<BLUser>>(dbu);

            return blu;
        }

        // CRUD

        // Izrada novog korisnika
        public BLUser CreateUser(string userName, string firstName, string lastName, string email, string password, int countryId)
        {
            // postoji li

            if (_dbc.Users.Any(user => user.Email == email))
            {
                throw new Exception($"Korisnik za Email: {email} već postoji!");
            }

            // Salt + Hash + Token

            (var salt, var b64Salt) = GenerateSalt();
            var b64Hash = CreateHash(password, salt);
            var b64SecToken = GenerateSecurityToken();

            // provjera države

            var c = _dbc.Countries.FirstOrDefault(x => x.Id == countryId);

            if (c == null)
            {
                throw new NotImplementedException($"Nema države!");
            }

            // Novi

            var dbu = new User
            {
                Username = userName,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PwdHash = b64Hash,
                PwdSalt = b64Salt,
                CreatedAt = DateTime.UtcNow, // sada
                SecurityToken = b64SecToken,
                Country = c,
                CountryOfResidenceId = countryId
            };

            _dbc.Users.Add(dbu);

            _dbc.SaveChanges();

            //var bLUser = UserMapper.FromModelToBLModel((IEnumerable<User>)dbUser);

            //return (BLUser)bLUser;

            var blu = _mpr.Map<BLUser>(dbu);

            return blu;
        }

        // Uredi korisnika
        public BLUser EditUser(int idUser, BLUser user)
        {
            var dbu = _dbc.Users.FirstOrDefault(u => u.Id == idUser);

            if (dbu == null)
            {
                throw new InvalidOperationException($"Nema korisnika {user}");
            }

            // property set
            dbu.FirstName = user.FirstName;
            dbu.LastName = user.LastName;
            dbu.Email = user.Email;
            dbu.Phone = user.Phone;
            dbu.CountryOfResidenceId = user.CountryOfResidenceId;

            _dbc.SaveChanges();

            var blu = _mpr.Map<BLUser>(dbu);

            return blu;
        }

        // Obriši korisnika
        public void DeleteUser(int idUser)
        {
            var dbu = _dbc.Users.FirstOrDefault(u => u.Id == idUser);

            if (dbu == null)
            {
                throw new InvalidOperationException($"Nema korisnika za id:{idUser}");
            }

            _dbc.Users.Remove(dbu);

            _dbc.SaveChanges();
        }

        // Soft delete korisnika
        public void SoftDeleteUser(int idUser)
        {
            var dbUser = _dbc.Users.FirstOrDefault(x => x.Id == idUser);

            if (dbUser == null)
            {
                throw new InvalidOperationException($"Nema korisnika za id:{idUser}");
            }

            dbUser.DeletedAt = DateTime.UtcNow; // set obrisano

            _dbc.SaveChanges();
        }

        // Promjena lozinke
        public void ChangePassword(string username, string newPassword)
        {
            var userToChangePassword
                = _dbc.Users.FirstOrDefault(x => x.Username == username && x.DeletedAt == null);

            if (userToChangePassword == null)
            {
                throw new InvalidOperationException($"Nema korisnika {username}");
            }

            (var salt, var b64Salt) = GenerateSalt();

            var b64Hash = CreateHash(newPassword, salt);

            userToChangePassword.PwdHash = b64Hash;
            userToChangePassword.PwdSalt = b64Salt;

            _dbc.SaveChanges();
        }

        // Potvrdi mail
        public void ConfirmEmail(string email, string securityToken)
        {
            var utc = _dbc.Users.FirstOrDefault(u => u.Email == email && u.SecurityToken == securityToken);

            if (utc == null)
            {
                throw new InvalidOperationException($"Neuspješna potvrda za mail {email}");
            }

            utc.IsConfirmed = true; // set potvrda

            _dbc.SaveChanges();
        }

        // jwt token
        public string GenerateJwtToken(string email)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cnfg["JWT:Key"]));

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                _cnfg["Jwt:Issuer"],
                _cnfg["Jwt:Audience"],
                claims,
                expires: DateTime.Now.AddDays(Convert.ToDouble(_cnfg["Jwt:ExpirationDays"])),
                signingCredentials: credentials
            );

            var encodedToken = new JwtSecurityTokenHandler().WriteToken(token);
            return encodedToken;
        }

        private static string GenerateSecurityToken()
        {
            byte[] securityToken = RandomNumberGenerator.GetBytes(256 / 8);
            string b64SecToken = Convert.ToBase64String(securityToken);

            return b64SecToken;
        }

        // https://pastebin.com/L0A5v0H2

        private static string CreateHash(string password, byte[] salt)
        {

            byte[] hash =
                KeyDerivation.Pbkdf2(
                    password: password,
                    salt: salt,
                    prf: KeyDerivationPrf.HMACSHA256,
                    iterationCount: 100000,
                    numBytesRequested: 256 / 8);
            string b64Hash = Convert.ToBase64String(hash);

            return b64Hash;
        }

        private static (byte[], string) GenerateSalt()
        {

            var salt = RandomNumberGenerator.GetBytes(128 / 8);
            var b64Salt = Convert.ToBase64String(salt);

            return (salt, b64Salt);
        }
    }
}
