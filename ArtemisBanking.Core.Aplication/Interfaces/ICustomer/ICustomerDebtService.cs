using ArtemisBanking.Core.Aplication.Dtos.AdminDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtemisBanking.Core.Aplication.Interfaces.ICustomer
{
    public interface ICustomerDebtService
    {
        Task<CustomerDebtResultDto> GetCustomerDebtsAsync();
    }
}
