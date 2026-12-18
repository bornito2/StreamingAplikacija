using System.ComponentModel.DataAnnotations;

namespace IntegracijskiModul.Models
{
    public partial class Notification
    {
        public int Id { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } 

        [Required]
        [MaxLength(256)]
        public string ReceiverEmail { get; set; } = null!;

        [MaxLength(256)]
        public string? Subject { get; set; }

        [Required]
        [MaxLength(1024)]
        public string Body { get; set; } = null!;

        public DateTime SentAt { get; set; }
    }
}
