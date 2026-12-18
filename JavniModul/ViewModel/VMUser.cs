using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JavniModul.ViewModel
{
    public class VMUser
    {
        public int Id { get; set; }

        [DisplayName("User name:")]
        [Required(ErrorMessage = "Obavezan unos!")]
        [StringLength(256)]
        public string Username { get; set; } = null!;

        [DisplayName("First name:")]
        [Required(ErrorMessage = "Obavezan unos!")]
        [StringLength(256)]
        public string FirstName { get; set; } = null!;

        [DisplayName("Last name:")]
        [Required(ErrorMessage = "Obavezan unos!")]
        [StringLength(256)]
        public string LastName { get; set; } = null!;

        [EmailAddress]
        [Required(ErrorMessage = "Obavezan unos!")]
        [StringLength(256)]
        public string Email { get; set; } = null!;

        public string PwdHash { get; set; } = null!;

        public string PwdSalt { get; set; } = null!;

        [Phone]
        public string Phone { get; set; }

        public bool IsConfirmed { get; set; }

        public string SecurityToken { get; set; }

        [DisplayName("Country id")]
        public int CountryOfResidenceId { get; set; }
        [DisplayName("Country")]
        public virtual VMCountry Country{ get; set; }


        [DisplayName("Created")]
        public DateTime CreatedAt { get; set; }

        [DisplayName("Deleted")]
        public DateTime? DeletedAt { get; set; }
    }
}
