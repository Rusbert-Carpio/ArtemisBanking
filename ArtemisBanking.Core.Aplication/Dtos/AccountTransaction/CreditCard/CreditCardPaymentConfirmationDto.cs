namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard
{
    public class CreditCardPaymentConfirmationDto
    {
        public string CardHolderName { get; set; } = string.Empty;
        public decimal AmountToPay { get; set; }
        public decimal CurrentDebt { get; set; }
    }
}
