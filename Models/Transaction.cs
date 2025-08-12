using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransferHubAPI.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionID { get; set; }
        
        [Required]
        public int AccountID { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Type { get; set; } = string.Empty; // Purchase, Redemption, Transfer
        
        [Required]
        public decimal Amount { get; set; }
        
        [Required]
        public decimal Units { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = string.Empty; // Pending, Completed, Failed
        
        // Navigation property
        [ForeignKey("AccountID")]
        public Account Account { get; set; } = null!;
    }
} 