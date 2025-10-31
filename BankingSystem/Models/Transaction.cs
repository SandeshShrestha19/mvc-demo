using BankingSystem.Models.Enums;

namespace BankingSystem.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public TransactionType TypeOfTransaction { get; set; }
        public decimal Amount { get; set; }
        public DateTime DateTime { get; set; } = DateTime.UtcNow;
    }
}
