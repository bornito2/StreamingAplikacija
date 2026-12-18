namespace IntegracijskiModul.RequsetModeli
{
    public class RequestUserCreate
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Pwd { get; set; }
        public int CountryId { get; set; }
    }
}
