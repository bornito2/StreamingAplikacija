using IntegracijskiModul.Modeli;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IntegracijskiModul.BLModels
{
    public class BLVideo
    {
        public int Id { get; set; }

        [Required]
        [DisplayName("Video")]
        [StringLength(256)]
        public string Name { get; set; } = null!;

        [DisplayName("Opis")]
        [StringLength(1024)]
        public string? Description { get; set; }

        public int? ImageId { get; set; }

        [DisplayName("Slika")]
        public virtual BLImage? Image { get; set; }

        [Required]
        [DisplayName("Trajanje")]
        public int TotalSeconds { get; set; }

        [Url]
        [DisplayName("Poveznica")]
        [StringLength(256)]
        public string? StreamingUrl { get; set; }

        [Required]
        public int GenreId { get; set; }

        [Required]
        [DisplayName("Napravljen")]
        public DateTime CreatedAt { get; set;  } //= DateTime.Now;

        [DisplayName("Žanr")]
        public virtual BLGenre Genre { get; set; } = null!;

        public virtual ICollection<BLVideoTag> VideoTags { get; set; } = new List<BLVideoTag>();

        [DisplayName("Oznake")]
        public List<Tag> Tags { get; set; } = null!;
    }
}
