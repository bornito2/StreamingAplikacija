using System.ComponentModel.DataAnnotations;

namespace IntegracijskiModul.Modeli
{
    public partial class Genre
    {
        public int Id { get; set; }

        //[Required]
        //[StringLength(256)]
        public string? Name { get; set; } = null!;

        //[StringLength(1024)]
        public string? Description { get; set; } 

        public virtual ICollection<Video> Videos { get; set; } = new List<Video>();
    }
}
