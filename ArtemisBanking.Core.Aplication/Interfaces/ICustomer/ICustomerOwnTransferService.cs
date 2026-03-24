using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;

namespace ArtemisBanking.Core.Aplication.Interfaces.Services
{
    public interface ICustomerOwnTransferService
    {
        Task<CustomerOwnTransferViewModel?> GetCreateViewModelAsync();
        Task PopulateOptionsAsync(CustomerOwnTransferViewModel vm);
        Task<OperationResult<CustomerOwnTransferViewModel>> ValidateAsync(CustomerOwnTransferViewModel vm);
        Task<OperationResult<bool>> ConfirmAsync(CustomerOwnTransferViewModel vm);
    }
}