namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerCreditCardTransactionViewModel
    {
        public DateTime Date { get; set; }

        public decimal Amount { get; set; }

        public string Commerce { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}