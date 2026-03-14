namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard
{
    public class CreditCardPaymentConfirmationDto
    {
        public string? CardHolderName { get; set; } 
        public decimal AmountToPay { get; set; }
        public decimal CurrentDebt { get; set; }
    }
}
