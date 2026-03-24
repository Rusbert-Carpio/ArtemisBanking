namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerDashboardViewModel
    {
        public List<CustomerSavingAccountViewModel> SavingAccounts { get; set; } 
        public List<CustomerLoanViewModel> Loans { get; set; } 
        public List<CustomerCreditCardViewModel> CreditCards { get; set; } 
    }
}