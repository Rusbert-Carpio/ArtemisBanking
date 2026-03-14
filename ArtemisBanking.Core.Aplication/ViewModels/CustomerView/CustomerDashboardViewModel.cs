namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerDashboardViewModel
    {
        public List<CustomerSavingAccountViewModel> SavingAccounts { get; set; } = new();
        public List<CustomerLoanViewModel> Loans { get; set; } = new();
        public List<CustomerCreditCardViewModel> CreditCards { get; set; } = new();
    }
}