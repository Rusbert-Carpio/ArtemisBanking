using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;

namespace ArtemisBanking.Core.Aplication.Interfaces.Services
{
    public interface ICustomerLoanPaymentService
    {
        Task<CustomerLoanPaymentViewModel?> GetCreateViewModelAsync();
        Task PopulateOptionsAsync(CustomerLoanPaymentViewModel vm);
        Task<OperationResult<CustomerLoanPaymentViewModel>> ValidateAsync(CustomerLoanPaymentViewModel vm);
        Task<OperationResult<bool>> ConfirmAsync(CustomerLoanPaymentViewModel vm);
    }
}