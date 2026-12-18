using System.ComponentModel.DataAnnotations;

namespace JavniModul.ViewModel
{
    public class VMNotification
    {
        public int Id { get; set; }

        [EmailAddress]
        [Required(ErrorMessage = "Obavezan unos!")]
        [StringLength(256)]
        public string ReceiverEmail { get; set; } = null!;

        public string Subject { get; set; }


        [Required(ErrorMessage = "Obavezan unos!")]
        [StringLength(1023)]
        public string Body { get; set; } = null!;

        public DateTime? SentAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
