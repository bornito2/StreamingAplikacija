using System.ComponentModel.DataAnnotations;

namespace IntegracijskiModul.Modeli
{
    public partial class Video
    {
        public int Id { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } // = DateTime.Now;

        [Required]
        [MaxLength(256)]
        public string Name { get; set; } = null!;

        [MaxLength(1024)]
        public string? Description { get; set; }

        [Required]
        public int GenreId { get; set; }

        [Required]
        public int TotalSeconds{ get; set; }

        [Url]
        [MaxLength(256)]
        public string? StreamingUrl { get; set; }

        public int? ImageId { get; set; }

        public virtual Image? Image { get; set; }

        public virtual Genre Genre { get; set; } = null!;

        public virtual ICollection<VideoTag> VideoTags { get; set; } = new List<VideoTag>();

    }
}
