using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedAPI.Models
{
    public class AuditLog
    {
        [Key]
        public int AuditID { get; set; }         
        public string TableName { get; set; }      
        public int RecordID { get; set; }        
        public string Operation { get; set; }      
        public string? OldValue { get; set; }    
        public string? NewValue { get; set; }
        public int? ChangedByUserID { get; set; }
        [ForeignKey("ChangedByUserID")]
        public User ChangedByUser { get; set; }
        public DateTime ChangedAt { get; set; }   
    }
}
