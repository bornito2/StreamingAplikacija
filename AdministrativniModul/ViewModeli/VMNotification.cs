using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AdministrativniModul.ViewModeli
{
    public class VMNotification
    {
        public int Id { get; set; }

        [EmailAddress]
        [Required(ErrorMessage = "Obavezan unos primatelja!")]
        [StringLength(256)]
        [DisplayName("Prima")]
        public string ReceiverEmail { get; set; } = null!;

        [StringLength(256)]
        [DisplayName("Naslov")]
        public string Subject { get; set; }


        [Required(ErrorMessage = "Obavezan unos!")]
        [StringLength(1024)]
        [DisplayName("Tekst")]
        public string Body { get; set; } = null!;

        [DisplayName("poslana")]
        public DateTime? SentAt { get; set; }

        [Required(ErrorMessage = "Obavezno!")]
        [DisplayName("Stvorena")]
        public DateTime CreatedAt { get; set; }
    }
}
