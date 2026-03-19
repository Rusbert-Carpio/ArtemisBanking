using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.ViewModels.TellerView.TransferToThirdParty
{
    public class TransferToThirdPartyViewModel
    {
        [Required(ErrorMessage = "Origin account number is required")]
        public string OriginAccountNumber { get; set; } = "";

        [Required(ErrorMessage = "Destination account number is required")]
        public string DestinationAccountNumber { get; set; } = "";

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        public string TellerId { get; set; } = "";
    }
}
