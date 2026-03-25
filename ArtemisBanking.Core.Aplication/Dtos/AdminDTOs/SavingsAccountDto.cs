using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction;

namespace ArtemisBanking.Core.Aplication.Dtos.SavingsAccount
{
    public class SavingsAccountDto
    {
        public int Id { get; set; }
        public string? AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public string? AccountType { get; set; }
        public string? Status { get; set; }
        public string? CustomerId { get; set; }
        public string? CustomerFullName { get; set; }
        public string? CustomerIdentification { get; set; }
        public decimal? BalanceAtCancellation { get; set; }
        public DateTime? CancelledAt { get; set; }
        public List<AccountTransactionDto>? Transactions { get; set; }
        public required string CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool HasError { get; set; }
        public List<string> Errors { get; set; }
    }
}