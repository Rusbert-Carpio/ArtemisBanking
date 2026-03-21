namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.TransferToThird
{
    public class ConfirmTransferToThirdPartyDto
    {
        public string? DestinationAccountHolder { get; set; }
        public decimal Amount { get; set; }
    }
}
