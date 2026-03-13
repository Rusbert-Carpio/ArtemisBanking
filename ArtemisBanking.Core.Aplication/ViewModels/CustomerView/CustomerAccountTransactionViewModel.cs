namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerAccountTransactionViewModel
    {
        public DateTime Date { get; set; }

        public decimal Amount { get; set; }

        public string TransactionType { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string OriginAccount { get; set; } = string.Empty;

        public string DestinationAccount { get; set; } = string.Empty;
    }
}