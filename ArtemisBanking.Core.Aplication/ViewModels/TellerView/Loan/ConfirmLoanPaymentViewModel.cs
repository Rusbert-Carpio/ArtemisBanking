namespace ArtemisBanking.Core.Aplication.ViewModels.TellerView.Loan
{
    public class ConfirmLoanPaymentViewModel
    {
        public string OriginAccountNumber { get; set; } = "";
        public string LoanNumber { get; set; } = "";
        public decimal Amount { get; set; }
        public string TellerId { get; set; } = "";
        public string LoanHolderName { get; set; } = "";
    }
}
