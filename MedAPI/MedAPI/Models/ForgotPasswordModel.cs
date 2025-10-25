using System.ComponentModel.DataAnnotations;

namespace MedAPI.Models
{
    public class ForgotPasswordModel
    {
        [Required(ErrorMessage = "Пожалуйста, введите Email")]
        [EmailAddress(ErrorMessage = "Некорректный формат Email")]
        public string Email { get; set; }

    }
}
