namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerAccountDetailViewModel
    {
        public CustomerSavingAccountViewModel Account { get; set; }
        public List<CustomerAccountTransactionViewModel> Transactions { get; set; }
    }
}