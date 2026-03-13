namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.TransferToThird
{
    public class TransferToThirdPartyDto
    {
        public required string OriginAccountNumber { get; set; }
        public required string DestinationAccountNumber { get; set; }
        public required decimal Amount { get; set; }
        public required string TellerId { get; set; }   
    }
}
