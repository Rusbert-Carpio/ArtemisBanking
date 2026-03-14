namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CashTransaction
{
    public class CashTransactionDto
    {
        public required string TellerId { get; set; }
        public required string AccountNumber { get; set; }
        public required decimal Amount { get; set; }
    }
}
