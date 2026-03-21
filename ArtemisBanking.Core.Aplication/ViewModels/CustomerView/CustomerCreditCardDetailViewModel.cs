namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerCreditCardDetailViewModel
    {
        public CustomerCreditCardViewModel CreditCard { get; set; } 
        public List<CustomerCreditCardTransactionViewModel> Transactions { get; set; } 
    }
}