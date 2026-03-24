using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;

namespace ArtemisBanking.Core.Aplication.Interfaces.Services
{
    public interface ICustomerCreditCardPaymentService
    {
        Task<CustomerCreditCardPaymentViewModel?> GetCreateViewModelAsync();
        Task PopulateOptionsAsync(CustomerCreditCardPaymentViewModel vm);
        Task<OperationResult<CustomerCreditCardPaymentViewModel>> ValidateAsync(CustomerCreditCardPaymentViewModel vm);
        Task<OperationResult<bool>> ConfirmAsync(CustomerCreditCardPaymentViewModel vm);
    }
}