namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerCreditCardTransactionViewModel
    {
        public DateTime Date { get; set; }

        public decimal Amount { get; set; }

        public string? Commerce { get; set; }        

        public string? Type { get; set; }

        public string? Status { get; set; }
    }
}