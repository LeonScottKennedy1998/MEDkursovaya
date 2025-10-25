using System.ComponentModel.DataAnnotations;

namespace MedAPI.Models
{
    public class ProfileViewModel
    {
        public int UserID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string AddressUser { get; set; } 

        // Настройки
        public string Theme { get; set; }
        public int PageSize { get; set; }
    }
}
