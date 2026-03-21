namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerLoanDetailViewModel
    {
        public CustomerLoanViewModel Loan { get; set; } 
        public List<CustomerLoanInstallmentViewModel> Installments { get; set; } 
    }
}