using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IntegracijskiModul.BLModels
{
    public class BLCountry
    {
        public int Id { get; set; }

        [Required]
        [StringLength(256)]
        [DisplayName("Država")]
        public string Name { get; set; } = null!;

        [Required]
        [StringLength(2, MinimumLength = 2)]
        public string Code { get; set; } = null!;
        public virtual ICollection<BLUser> Users { get; set; } = new List<BLUser>();
    }
}
