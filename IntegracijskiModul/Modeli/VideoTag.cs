using System.ComponentModel.DataAnnotations;

namespace IntegracijskiModul.Modeli
{
    public partial class VideoTag
    {
        public int Id { get; set; }

        [Required]
        public int VideoId { get; set; }

        [Required]
        public int TagId { get; set; }

        public virtual Tag Tag { get; set; } = null!;
        public virtual Video Video { get; set; } = null!;

    }
}
