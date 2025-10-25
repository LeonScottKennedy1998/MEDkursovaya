using System.ComponentModel.DataAnnotations;

namespace MedAPI.Models
{
    public class RegisterModel
    {
        [Key]
        public int UserID { get; set; }

        public string LastName { get; set; }

        public string FirstName { get; set; }
        public string? Patronymic { get; set; }


        public string? Email { get; set; }

        public string? Username { get; set; }

        [DataType(DataType.Password)]
        public string? PasswordUser { get; set; }

        public string? AddressUser { get; set; }

        public int RoleID { get; set; } 
    }
}
