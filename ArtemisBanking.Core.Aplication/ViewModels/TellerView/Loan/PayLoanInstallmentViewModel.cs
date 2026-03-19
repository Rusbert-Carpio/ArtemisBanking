using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.ViewModels.TellerView.Loan
{
    public class PayLoanInstallmentViewModel
    {
        [Required(ErrorMessage = "Origin account number is required")]
        public string OriginAccountNumber { get; set; } = "";

        [Required(ErrorMessage = "Loan number is required")]
        public string LoanNumber { get; set; } = "";

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        public string TellerId { get; set; } = "";
    }
}
