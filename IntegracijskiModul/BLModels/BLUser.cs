using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IntegracijskiModul.BLModels
{
    public class BLUser
    {
        public int Id { get; set; }

        [Required]
        [DisplayName("Ime")]
        [StringLength(256)]
        public string FirstName { get; set; } = null!;

        [Required]
        [DisplayName("Prezime")]
        [StringLength(256)]
        public string LastName { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        [DisplayName("Korisničko ime")]
        public string Username { get; set; } = null!;

        [Required]
        [EmailAddress]
        [DisplayName("Email adresa")]
        [StringLength(256)]
        public string Email { get; set; } = null!;

        [Phone]
        [DisplayName("Broj telefona")]
        [StringLength(256)]
        public string? Phone { get; set; }

        [Required]
        [StringLength(256)]
        public string PwdHash { get; set; } = null!;

        [Required]
        [StringLength(256)]
        public string PwdSalt { get; set; } = null!;

        [StringLength(256)]
        public string? SecurityToken { get; set; }

        [Required]
        [DisplayName("Potvrđen")]
        public bool IsConfirmed { get; set; }

        [Required]
        [DisplayName("Napravljen")]
        public DateTime CreatedAt { get; set; }

        [DisplayName("Obrisan")]
        public DateTime? DeletedAt { get; set; }

        [Required]
        public int CountryOfResidenceId { get; set; }

        [DisplayName("Država")]
        public virtual BLCountry Country { get; set; } = null!;
    }
}
