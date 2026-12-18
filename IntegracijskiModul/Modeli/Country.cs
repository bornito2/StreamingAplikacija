using System.ComponentModel.DataAnnotations;

namespace IntegracijskiModul.Modeli
{
    public partial class Country
    {
        public int Id { get; set; }

        //[Required]
        //[StringLength(2,MinimumLength =2)]
        public string? Code { get; set; } = null!;

        //[Required]
        //[StringLength(256)]
        public string? Name { get; set; } = null!;

        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}
