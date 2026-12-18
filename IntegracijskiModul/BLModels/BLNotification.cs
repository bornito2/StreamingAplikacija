using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IntegracijskiModul.BLModels
{
    public class BLNotification
    {
        public int Id { get; set; }

        [Required]
        [StringLength(256)]
        [DisplayName("Prima")]
        public string ReceiverEmail { get; set; } = null!;

        [StringLength(256)]
        [DisplayName("Naslov")]
        public string? Subject { get; set; }

        [Required]
        [MaxLength(1024)]
        [DisplayName("Tekst")]
        public string Body { get; set; } = null!;

        [Required]
        [DisplayName("Stvorena")]
        public DateTime CreatedAt { get; set; }

        [DisplayName("Poslana")]
        public DateTime SentAt { get; set; }
    }
}
