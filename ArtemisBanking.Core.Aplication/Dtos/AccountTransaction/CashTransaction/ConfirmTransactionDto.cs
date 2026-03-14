namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CashTransaction
{
    public class ConfirmTransactionDto
    {
        public string CustomerName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
