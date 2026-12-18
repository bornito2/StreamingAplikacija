using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AdministrativniModul.ViewModeli
{
    public class VMRegistration
    {
        [StringLength(50)]
        [Required(ErrorMessage = "Obavezan unos!")]
        [DisplayName("Korisničko ime")]
        public string Username { get; set; }

        [StringLength(256)]
        [Required(ErrorMessage = "Obavezan unos!")]
        [EmailAddress]
        [DisplayName("Email adresa")]
        public string Email { get; set; }

        [StringLength(256)]
        [Required(ErrorMessage = "Obavezan unos!")]
        [EmailAddress]
        [DisplayName("Potvrdi email")]
        [Compare("Email", ErrorMessage = "Email ne odgovara!")]
        public string EmailConfirm { get; set; }

        [StringLength(256)]
        [DisplayName("Ime")]
        [Required(ErrorMessage = "Obavezan unos!")]
        public string FirstName { get; set; }

        [StringLength(256)]
        [DisplayName("Prezime")]
        [Required(ErrorMessage = "Obavezan unos!")]
        public string LastName { get; set; }

        [StringLength(256)]
        [Phone]
        [DisplayName("Telefonski broj")]
        public string Phone { get; set; }

        [DisplayName("Lozinka")]
        [Required(ErrorMessage = "Obavezan unos!")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Obavezan unos!")]
        [DisplayName("Ponovi lozinku")]
        [Compare("Password", ErrorMessage = "Lozinka ne odgovara!")]
        public string PasswordConfirm { get; set; }

        [DisplayName("ID Države")]
        public int CountryOfResidenceId { get; set; }
    }
}
