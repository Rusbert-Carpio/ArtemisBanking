using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;

namespace ArtemisBanking.Core.Aplication.Interfaces.Services
{
    public interface IBeneficiaryService
    {
        Task<List<CustomerBeneficiaryViewModel>> GetAllByCustomerIdAsync(string customerId);
        Task<string?> AddAsync(SaveBeneficiaryViewModel vm, string customerId);
        Task<bool> DeleteAsync(int id, string customerId);
    }
}