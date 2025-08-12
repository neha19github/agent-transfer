using System.ComponentModel.DataAnnotations;

namespace TransferHubAPI.Models
{
    public class Fund
    {
        [Key]
        public int FundID { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public decimal NAV { get; set; } // Net Asset Value
        
        [Required]
        [StringLength(10)]
        public string Currency { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string FundType { get; set; } = string.Empty; // Equity, Debt, Hybrid, etc.
        
        // Navigation properties
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
        public ICollection<Dividend> Dividends { get; set; } = new List<Dividend>();
    }
} 