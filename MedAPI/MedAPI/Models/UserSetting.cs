using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MedAPI.Models
{
    public class UserSetting
    {
        [Key]
        public int SettingID { get; set; }

        [ForeignKey("User")]
        public int UserID { get; set; }

        public string Theme { get; set; } = "light";
        public int PageSize { get; set; } = 20;

        public virtual User User { get; set; }
    }
}
