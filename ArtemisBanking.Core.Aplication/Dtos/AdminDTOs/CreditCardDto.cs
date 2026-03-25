using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Aplication.Dtos.CreditCard
{
    public class CreditCardDto
    {
        public int Id { get; set; }
        public required string CardNumber { get; set; }
        public string? LastFourDigits => CardNumber.Length >= 4
            ? CardNumber[^4..] : CardNumber;
        public required string CustomerId { get; set; }
        public string? CustomerFullName { get; set; }
        public required string AdminId { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal CurrentDebit { get; set; }
        public decimal AvailableBalance => CreditLimit - CurrentDebit;
        public required string ExpirationDate { get; set; }
        public required string Status { get; set; }
        public string? CvcPlain { get; set; }
        public string? CustomerIdentification { get; set; }

        public int CutDay { get; set; }
        public DateTime? LastCutDate { get; set; }
        public DateTime? PaymentDueDate { get; set; }
        public decimal BalanceAtCut { get; set; }
        public decimal MinimumPayment { get; set; }
        public bool CutProcessed { get; set; }
        public bool IsPaymentOverdue =>
            PaymentDueDate.HasValue && DateTime.UtcNow > PaymentDueDate;
        public DateTime CreatedDate { get; set; }
        public bool HasError { get; set; }
        public List<string> Errors { get; set; } = [];
        public ICollection<CreditCardTransaction>? CardTransactions { get; set; }
    }
}