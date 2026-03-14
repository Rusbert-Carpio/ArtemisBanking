namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerAccountTransactionViewModel
    {
        public DateTime Date { get; set; }

        public decimal Amount { get; set; }

        public string? TransactionType { get; set; }

        public string? Status { get; set; }

        public string? OriginAccount { get; set; }

        public string? DestinationAccount { get; set; } = string.Empty;
    }
}