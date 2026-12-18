using System.ComponentModel;

namespace JavniModul.ViewModel
{
    public class VMLogin
    {
        [DisplayName("Korisničko ime")]
        public string Username { get; set; }

        [DisplayName("Lozinka")]
        public string Password { get; set; }

        [DisplayName("Ostani prijavljen")]
        public bool StaySignedIn { get; set; }
        public string? RedirectUrl { get; set; }
    }
}
