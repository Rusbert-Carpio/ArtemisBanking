using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;

namespace ArtemisBanking.Core.Aplication.Interfaces.Services
{
    public interface ICustomerXpressService
    {
        Task<CustomerXpressTransferViewModel?> GetCreateViewModelAsync();
        Task PopulateOptionsAsync(CustomerXpressTransferViewModel vm);
        Task<OperationResult<CustomerXpressTransferViewModel>> ValidateAsync(CustomerXpressTransferViewModel vm);
        Task<OperationResult<bool>> ConfirmAsync(CustomerXpressTransferViewModel vm);
    }
}