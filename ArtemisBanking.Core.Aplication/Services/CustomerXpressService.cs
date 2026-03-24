using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.TransferToThird;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class CustomerXpressService : ICustomerXpressService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IAccountTransactionCustomerService _AccountTransactionCustomerService;

        public CustomerXpressService(
            IRepositoryFactory repositoryFactory,
            IApplicationUserService applicationUserService,
            IAccountTransactionCustomerService AccountTransactionCustomerService)
        {
            _repositoryFactory = repositoryFactory;
            _applicationUserService = applicationUserService;
            _AccountTransactionCustomerService = AccountTransactionCustomerService;
        }

        public async Task<CustomerXpressTransferViewModel?> GetCreateViewModelAsync()
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return null;

            var vm = new CustomerXpressTransferViewModel();
            await PopulateOptionsAsync(vm);

            return vm;
        }

        public async Task PopulateOptionsAsync(CustomerXpressTransferViewModel vm)
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
            {
                vm.OriginAccounts = new();
                return;
            }

            var accountRepo = _repositoryFactory.GetRepository<SavingAccount>();

            var savingAccounts = await accountRepo
                .Query()
                .Where(a => !a.IsDeleted && a.CustomerId == loggedUser.Id && a.IsActive)
                .OrderBy(a => a.AccountId)
                .ToListAsync();

            vm.OriginAccounts = savingAccounts
                .Select(a => new SelectListItem
                {
                    Value = a.AccountId.ToString(),
                    Text = $"{a.AccountId} - Balance: {a.Balance:C}"
                })
                .ToList();
        }

        public async Task<OperationResult<CustomerXpressTransferViewModel>> ValidateAsync(CustomerXpressTransferViewModel vm)
        {
            var result = new OperationResult<CustomerXpressTransferViewModel>
            {
                Success = false,
                Data = vm
            };

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
            {
                result.Messages.Add("Usuario no autenticado.");
                return result;
            }

            await PopulateOptionsAsync(vm);

            var dto = new TransferToThirdPartyDto
            {
                OriginAccountNumber = vm.OriginAccountNumber,
                DestinationAccountNumber = vm.DestinationAccountNumber,
                Amount = vm.Amount,
                TellerId = loggedUser.Id!
            };

            var validation = await _AccountTransactionCustomerService.ValidateThirdPartyTransfer(dto);

            if (!validation.Success || validation.Data == null)
            {
                result.Messages.AddRange(validation.Messages);
                return result;
            }

            vm.DestinationAccountHolder = validation.Data.DestinationAccountHolder;

            result.Success = true;
            result.Data = vm;
            return result;
        }

        public async Task<OperationResult<bool>> ConfirmAsync(CustomerXpressTransferViewModel vm)
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
            {
                return new OperationResult<bool>
                {
                    Success = false,
                    Data = false,
                    Messages = new List<string> { "Usuario no autenticado." }
                };
            }

            var dto = new TransferToThirdPartyDto
            {
                OriginAccountNumber = vm.OriginAccountNumber,
                DestinationAccountNumber = vm.DestinationAccountNumber,
                Amount = vm.Amount,
                TellerId = loggedUser.Id!
            };

            return await _AccountTransactionCustomerService.TransferToThirdPartyAsync(dto);
        }
    }
}