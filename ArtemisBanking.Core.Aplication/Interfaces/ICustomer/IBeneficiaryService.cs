using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;

namespace ArtemisBanking.Core.Aplication.Interfaces.Services
{
    public interface IBeneficiaryService
    {
        Task<List<CustomerBeneficiaryViewModel>?> GetAllAsync();
        Task<SaveBeneficiaryViewModel?> GetCreateViewModelAsync();
        Task<string?> AddAsync(SaveBeneficiaryViewModel vm);
        Task<bool?> DeleteAsync(int id);
    }
}