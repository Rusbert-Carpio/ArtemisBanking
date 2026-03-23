namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerAccountDetailViewModel
    {
        public CustomerSavingAccountViewModel Account { get; set; } = new();
        public List<CustomerAccountTransactionViewModel> Transactions { get; set; } = new();
    }
}