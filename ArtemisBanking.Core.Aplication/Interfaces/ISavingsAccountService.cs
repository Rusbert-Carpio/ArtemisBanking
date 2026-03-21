using ArtemisBanking.Core.Aplication.Dtos.SavingsAccount;
using ArtemisBanking.Core.Aplication.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtemisBanking.Core.Aplication.Interfaces
{
    public interface ISavingsAccountService
    {
        Task<List<SavingsAccountDto>> GetAllAsync();
        Task<SavingsAccountDto> CreateAsync(SavingsAccountViewModel vm);
        Task<SavingsAccountDto> GetByIdAsync(int id);
        Task<List<SavingsAccountDto>> GetByCustomerIdAsync(string customerId);
        Task UpdateAsync(SavingsAccountViewModel vm);
        Task CancelAsync(int id);
        Task ChangeStatusAsync(int id);
    }
}
