using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransferHubAPI.Models
{
    public class Dividend
    {
        [Key]
        public int DividendID { get; set; }
        
        [Required]
        public int FundID { get; set; }
        
        [Required]
        public decimal Amount { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        [StringLength(20)]
        public string ReinvestmentOption { get; set; } = string.Empty; // Reinvest, Payout
        
        // Navigation property
        [ForeignKey("FundID")]
        public Fund Fund { get; set; } = null!;
    }
} 