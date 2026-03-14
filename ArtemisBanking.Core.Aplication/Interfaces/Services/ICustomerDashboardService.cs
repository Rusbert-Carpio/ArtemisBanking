using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;

namespace ArtemisBanking.Core.Aplication.Interfaces.Services
{
    public interface ICustomerDashboardService
    {
        Task<CustomerDashboardViewModel> GetDashboardAsync(string customerId);
        Task<List<CustomerAccountTransactionViewModel>> GetAccountTransactionsAsync(int savingAccountId, string customerId);
        Task<List<CustomerLoanInstallmentViewModel>> GetLoanInstallmentsAsync(int loanId, string customerId);
        Task<List<CustomerCreditCardTransactionViewModel>> GetCreditCardTransactionsAsync(int creditCardId, string customerId);
    }
}