namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerCreditCardViewModel
    {
        public int Id { get; set; }

        public string CardNumber { get; set; } = string.Empty;

        public decimal CreditLimit { get; set; }

        public decimal CurrentDebit { get; set; }

        public DateTime ExpirationDate { get; set; }
    }
}