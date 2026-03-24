using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;

namespace ArtemisBanking.Core.Aplication.Interfaces.Services
{
    public interface ICustomerTransferService
    {
        Task<CustomerTransferViewModel?> GetCreateViewModelAsync();
        Task PopulateOptionsAsync(CustomerTransferViewModel vm);
        Task<OperationResult<CustomerTransferViewModel>> ValidateAsync(CustomerTransferViewModel vm);
        Task<OperationResult<bool>> ConfirmAsync(CustomerTransferViewModel vm);
    }
}