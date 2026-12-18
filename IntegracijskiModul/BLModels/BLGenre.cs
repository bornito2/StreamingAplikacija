using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IntegracijskiModul.BLModels
{
    public class BLGenre
    {
        public int Id { get; set; }

        [Required]
        [StringLength(256)]
        [DisplayName("Žanr")]
        public string Name { get; set; } = null!;

        [StringLength(1024)]
        [DisplayName("Opis")]
        public string Description { get; set; } = null!;
        public virtual ICollection<BLVideo> Videos { get; set; } = new List<BLVideo>(); // public List<string>? Videos { get; set; }
    }
}
