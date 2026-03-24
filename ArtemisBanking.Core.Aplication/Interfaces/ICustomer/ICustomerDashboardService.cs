using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;

namespace ArtemisBanking.Core.Aplication.Interfaces.Services
{
    public interface ICustomerDashboardService
    {
        Task<CustomerDashboardViewModel?> GetDashboardAsync();
        Task<CustomerAccountDetailViewModel?> GetAccountDetailAsync(int savingAccountId);
        Task<CustomerLoanDetailViewModel?> GetLoanDetailAsync(int loanId);
        Task<CustomerCreditCardDetailViewModel?> GetCreditCardDetailAsync(int creditCardId);
    }
}