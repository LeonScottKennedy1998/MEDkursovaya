namespace Med.Models
{
    public class AuthUser
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string? Patronymic { get; set; }
        public string Role { get; set; }
    }
}
