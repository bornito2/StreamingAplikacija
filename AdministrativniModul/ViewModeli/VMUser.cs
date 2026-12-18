using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AdministrativniModul.ViewModeli
{
    public class VMUser
    {
        public int Id { get; set; }

        [DisplayName("Korisničko ime:")]
        [Required(ErrorMessage = "Obavezan unos!")]
        [StringLength(256)]
        public string Username { get; set; } = null!;

        [DisplayName("Ime:")]
        [Required(ErrorMessage = "Obavezan unos!")]
        [StringLength(256)]
        public string FirstName { get; set; } = null!;

        [DisplayName("Prezime:")]
        [Required(ErrorMessage = "Obavezan unos!")]
        [StringLength(256)]
        public string LastName { get; set; } = null!;

        [DisplayName("Email adresa:")]
        [EmailAddress]
        [Required(ErrorMessage = "Obavezan unos!")]
        [StringLength(256)]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(256)]
        public string PwdHash { get; set; } = null!;

        [Required]
        [StringLength(256)]
        public string PwdSalt { get; set; } = null!;

        [Phone]
        [StringLength(256)]
        public string Phone { get; set; }

        [Required]
        [DisplayName("Potvrđen")]
        public bool IsConfirmed { get; set; }

        [StringLength(256)]
        public string SecurityToken { get; set; }

        [Required(ErrorMessage = "Obavezno!")]
        [DisplayName("ID Države")]
        public int CountryOfResidenceId { get; set; }

        [DisplayName("Država")]
        public virtual VMCountry Country { get; set; }

        [Required]
        [DisplayName("Napravljen")]
        public DateTime CreatedAt { get; set; }

        [DisplayName("Obrisan")]
        public DateTime? DeletedAt { get; set; }
    }
}
