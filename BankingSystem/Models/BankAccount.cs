using System.ComponentModel.DataAnnotations;

namespace BankingSystem.Models
{
    public class BankAccount
    {
        public int AccountNumber { get; set; }
        [Required]
        public string HolderName { get; set; }
        public double Balance { get; set; }
    }
}
