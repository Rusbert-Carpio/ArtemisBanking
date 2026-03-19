namespace ArtemisBanking.Core.Aplication.ViewModels.TellerView.TransferToThirdParty
{
    public class ConfirmTransferToThirdPartyViewModel
    {
        public string? OriginAccountNumber { get; set; } 
        public string? DestinationAccountNumber { get; set; }
        public decimal Amount { get; set; }
        public string? TellerId { get; set; } 
        public string? DestinationAccountHolder { get; set; }
    }
}
