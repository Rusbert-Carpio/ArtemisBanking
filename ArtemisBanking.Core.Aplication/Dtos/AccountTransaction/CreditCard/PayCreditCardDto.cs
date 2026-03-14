namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard
{
    public class PayCreditCardDto
    {
        public required string OriginAccountNumber { get; set; }
        public required string CreditCardNumber { get; set; }
        public decimal Amount { get; set; }
        public required string TellerId { get; set; }
    }
}
