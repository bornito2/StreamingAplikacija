using System.ComponentModel.DataAnnotations;

namespace IntegracijskiModul.Modeli
{
    public partial class User
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = null!;

        [Required]
        [StringLength(256)]
        public string FirstName { get; set; } = null!;

        [Required]
        [StringLength(256)]
        public string LastName { get; set; } = null!;

        [Required]
        [StringLength(256)]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(256)]
        public string PwdHash { get; set; } = null!;

        [Required]
        [StringLength(256)]
        public string PwdSalt { get; set; } = null!;

        public string? Phone { get; set; }

        [Required]
        public bool IsConfirmed { get; set; }

        [StringLength(256)]
        public string? SecurityToken { get; set; }

        [Required]
        public int CountryOfResidenceId { get; set; } 

        public virtual Country Country { get; set; } = null!;

    }
}
