using System.ComponentModel.DataAnnotations;

namespace TransferHubAPI.Models
{
    public class Investor
    {
        [Key]
        public int InvestorID { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
        
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string KYCStatus { get; set; } = string.Empty; // Active, Pending, Rejected
        
        // Navigation property
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
} 