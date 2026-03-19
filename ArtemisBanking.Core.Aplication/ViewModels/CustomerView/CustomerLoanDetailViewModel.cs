namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerLoanDetailViewModel
    {
        public CustomerLoanViewModel Loan { get; set; } = new();
        public List<CustomerLoanInstallmentViewModel> Installments { get; set; } = new();
    }
}