using System.ComponentModel.DataAnnotations;

namespace TransferHubAPI.Models
{
    public class Intermediary
    {
        [Key]
        public int IntermediaryID { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Type { get; set; } = string.Empty; // Broker, Bank, DistributionPartner, etc.
        
        [Required]
        public int AccountsManaged { get; set; }
    }
} 