using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransferHubAPI.Models
{
    public class Account
    {
        [Key]
        public int AccountID { get; set; }
        
        [Required]
        public int InvestorID { get; set; }
        
        [Required]
        public int FundID { get; set; }
        
        [Required]
        public decimal UnitsHeld { get; set; }
        
        [Required]
        [StringLength(50)]
        public string AccountType { get; set; } = string.Empty; // Regular, SIP, Premium, etc.
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = string.Empty; // Active, Inactive, Suspended
        
        // Navigation properties
        [ForeignKey("InvestorID")]
        public Investor Investor { get; set; } = null!;
        
        [ForeignKey("FundID")]
        public Fund Fund { get; set; } = null!;
        
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
} 