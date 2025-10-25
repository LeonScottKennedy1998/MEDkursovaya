using System.ComponentModel.DataAnnotations;

namespace MedAPI.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        public string LastName { get; set; }

        public string FirstName { get; set; }

        public string? Patronymic { get; set; }

        public string Email { get; set; }

        public string Username { get; set; }

        public string PasswordUser { get; set; }

        public string AddressUser { get; set; }

        public int RoleID { get; set; }
        public virtual List<Order> Orders { get; set; } = new List<Order>();
        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }
    }
}
