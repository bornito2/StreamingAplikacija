using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JavniModul.ViewModel
{
    public class VMRegistration
    {
        // https://pastebin.com/0gBE6ctQ

        [DisplayName("Korisničko ime")]
        public string Username { get; set; }

        [EmailAddress]
        [DisplayName("E-mail")]
        public string Email { get; set; }

        [EmailAddress]
        [DisplayName("Potvrdi e-mail")]
        [Compare("Email")]
        public string EmailConfirm { get; set; }

        [DisplayName("Ime")]
        public string FirstName { get; set; }

        [DisplayName("Prezime")]
        public string LastName { get; set; }

        [DisplayName("Telefonski broj")]
        [Phone]
        public string Phone { get; set; }

        [DisplayName("Lozinka")]
        public string Password { get; set; }

        [DisplayName("Ponovi lozinku")]
        [Compare("Password")]
        public string PasswordConfirm { get; set; }

        [DisplayName("Država")]
        public int CountryOfResidenceId { get; set; }
    }
}
