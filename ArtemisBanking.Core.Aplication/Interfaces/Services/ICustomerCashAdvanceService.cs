using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;

namespace ArtemisBanking.Core.Aplication.Interfaces.Services
{
    public interface ICustomerCashAdvanceService
    {
        Task<CustomerCashAdvanceViewModel?> GetCreateViewModelAsync();
        Task PopulateOptionsAsync(CustomerCashAdvanceViewModel vm);
        Task<OperationResult<CustomerCashAdvanceViewModel>> ValidateAsync(CustomerCashAdvanceViewModel vm);
        Task<OperationResult<bool>> ConfirmAsync(CustomerCashAdvanceViewModel vm);
    }
}