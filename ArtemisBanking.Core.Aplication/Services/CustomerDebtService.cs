using ArtemisBanking.Core.Aplication.Dtos.AdminDTOs;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.ICustomer;
using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class CustomerDebtService : ICustomerDebtService
    {
        private readonly IApplicationUserService _userService;
        private readonly IRepositoryFactory _repositoryFactory;

        public CustomerDebtService(
            IApplicationUserService userService,
            IRepositoryFactory repositoryFactory)
        {
            _userService = userService;
            _repositoryFactory = repositoryFactory;
        }

        public async Task<CustomerDebtResultDto> GetCustomerDebtsAsync()
        {
            var customers = await _userService.GetAllActiveAsync();

            var customerList = customers
                .Where(u => u.UserType == "Customer")
                .ToList();

            var cardRepo = _repositoryFactory.GetRepository<CreditCard>();
            var loanRepo = _repositoryFactory.GetRepository<Loan>();

            var customerDebts = new Dictionary<string, decimal>();

            foreach (var customer in customerList)
            {
                var cards = await cardRepo.GetAllAsync(
                    x => x.CustomerId == customer.Id
                         && x.Status == CreditCardStatus.Active
                         && !x.IsDeleted);

                var loans = await loanRepo.GetAllAsync(
                    x => x.CustomerId == customer.Id
                         && x.Status == LoanStatus.Active
                         && !x.IsDeleted);

                customerDebts[customer.Id] =
                    cards.Sum(c => c.CurrentDebit) +
                    loans.Sum(l => l.Capital);
            }

            var systemAverage = customerDebts.Any()
                ? Math.Round(customerDebts.Values.Average(), 2)
                : 0;

            return new CustomerDebtResultDto
            {
                Customers = customerList,
                CustomerDebts = customerDebts,
                SystemAverage = systemAverage
            };
        }
    }
}
