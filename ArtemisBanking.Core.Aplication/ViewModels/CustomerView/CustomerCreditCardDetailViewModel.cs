namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerCreditCardDetailViewModel
    {
        public CustomerCreditCardViewModel CreditCard { get; set; } = new();
        public List<CustomerCreditCardTransactionViewModel> Transactions { get; set; } = new();
    }
}