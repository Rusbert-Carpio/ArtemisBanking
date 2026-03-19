using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.ViewModels.TellerView.Deposit
{
    public class DepositTransactionViewModel
    {
        [Required(ErrorMessage = "Account number is required")]
        public string? AccountNumber { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        public string? TellerId { get; set; }
    }
}
