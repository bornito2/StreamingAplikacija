using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IntegracijskiModul.BLModels
{
    public class BLTag
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [DisplayName("Oznaka")]
        public string Name { get; set; } = null!;

        public virtual ICollection<BLVideoTag> VideoTags { get; set; } = new List<BLVideoTag>();
    }
}
