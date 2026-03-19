namespace ArtemisBanking.Core.Aplication.ViewModels.TellerView.CreditCard
{
    public class CreditCardPaymentConfirmationViewModel
    {
        public string CardHolderName { get; set; } = "";
        public decimal CurrentDebt { get; set; }
        public decimal AmountToPay { get; set; }

        // Hidden fields para el POST de confirmación
        public string CreditCardNumber { get; set; } = "";
        public string OriginAccountNumber { get; set; } = "";
        public string TellerId { get; set; } = "";
    }
}
