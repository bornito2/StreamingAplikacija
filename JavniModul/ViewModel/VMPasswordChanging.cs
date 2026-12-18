using System.ComponentModel;

namespace JavniModul.ViewModel
{
    public class VMPasswordChanging
    {
        // https://pastebin.com/0gBE6ctQ

        [DisplayName("Korisničko ime")]
        public string Username { get; set; }

        [DisplayName("Lozinka")]
        public string Password { get; set; }

        [DisplayName("Nova lozinka")]
        public string NewPassword { get; set; }
    }
}
