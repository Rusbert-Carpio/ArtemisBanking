namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.OwnTransfer
{
    public class OwnTransferDto
    {
        public string OriginAccountNumber { get; set; } = string.Empty;
        public string DestinationAccountNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string CustomerId { get; set; } = string.Empty;
    }
}