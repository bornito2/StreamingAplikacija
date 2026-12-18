using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AdministrativniModul.ViewModeli
{
    public class VMCountry
    {
        public int Id { get; set; }

        [DisplayName("Kod")]
        [Required]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "Kod mora biti dug 2 znaka!")]
        public string Code { get; set; }

        [DisplayName("Država")]
        [Required(ErrorMessage = "Obavezan unos!")]
        [StringLength(256, MinimumLength = 1)]
        public string Name { get; set; } 

        public virtual ICollection<VMUser> Users { get; set; } = new List<VMUser>();
    }
}
