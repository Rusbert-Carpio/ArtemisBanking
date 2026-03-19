namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard
{
    public class CashAdvanceDto
    {
        public required string CreditCardNumber { get; set; }
        public required string DestinationAccountNumber { get; set; }
        public required decimal Amount { get; set; }
        public required string TellerId { get; set; }
    }
}