using ArtemisBanking.Core.Aplication.Dtos.CreditCard;
using ArtemisBanking.Core.Aplication.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtemisBanking.Core.Aplication.Interfaces
{
    public interface ICreditCardService
    {
        Task<CreditCardDto> GetByIdAsync(int id);
        Task<List<CreditCardDto>> GetAllAsync();
        Task<List<CreditCardDto>> GetByCustomerIdAsync(string customerId);
        Task<CreditCardDto> CreateAsync(CreditCardViewModel vm);
        Task UpdateCreditLimitAsync(int id, decimal newLimit, int cutDay);
        Task ProcessCutAsync(int id);
        Task PayAsync(int id, decimal amount);
        Task CancelAsync(int id);
    }
}
