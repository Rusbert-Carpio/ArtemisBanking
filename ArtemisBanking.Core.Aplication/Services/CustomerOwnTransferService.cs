using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class CustomerOwnTransferService : ICustomerOwnTransferService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IApplicationUserService _applicationUserService;

        public CustomerOwnTransferService(
            IRepositoryFactory repositoryFactory,
            IApplicationUserService applicationUserService)
        {
            _repositoryFactory = repositoryFactory;
            _applicationUserService = applicationUserService;
        }

        public async Task<CustomerOwnTransferViewModel?> GetCreateViewModelAsync()
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return null;

            var vm = new CustomerOwnTransferViewModel();
            await PopulateOptionsAsync(vm);

            return vm;
        }

        public async Task PopulateOptionsAsync(CustomerOwnTransferViewModel vm)
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
            {
                vm.OriginAccounts = new();
                vm.DestinationAccounts = new();
                return;
            }

            var accountRepo = _repositoryFactory.GetRepository<SavingAccount>();

            var accounts = await accountRepo
                .Query()
                .Where(a => !a.IsDeleted && a.CustomerId == loggedUser.Id && a.IsActive)
                .OrderBy(a => a.AccountId)
                .ToListAsync();

            var items = accounts
                .Select(a => new SelectListItem
                {
                    Value = a.AccountId.ToString(),
                    Text = $"{a.AccountId} - Balance: {a.Balance:C}"
                })
                .ToList();

            vm.OriginAccounts = items;
            vm.DestinationAccounts = items
                .Select(x => new SelectListItem
                {
                    Value = x.Value,
                    Text = x.Text
                })
                .ToList();
        }

        public async Task<OperationResult<CustomerOwnTransferViewModel>> ValidateAsync(CustomerOwnTransferViewModel vm)
        {
            var result = new OperationResult<CustomerOwnTransferViewModel>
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

            if (vm.OriginAccountNumber == vm.DestinationAccountNumber)
            {
                result.Messages.Add("La cuenta de origen no puede ser igual a la cuenta de destino.");
                return result;
            }

            if (!int.TryParse(vm.OriginAccountNumber, out int originAccountNumber))
            {
                result.Messages.Add("La cuenta de origen no es válida.");
                return result;
            }

            if (!int.TryParse(vm.DestinationAccountNumber, out int destinationAccountNumber))
            {
                result.Messages.Add("La cuenta de destino no es válida.");
                return result;
            }

            var accountRepo = _repositoryFactory.GetRepository<SavingAccount>();

            var origin = await accountRepo
                .Query()
                .FirstOrDefaultAsync(a =>
                    !a.IsDeleted &&
                    a.CustomerId == loggedUser.Id &&
                    a.AccountId == originAccountNumber &&
                    a.IsActive);

            var destination = await accountRepo
                .Query()
                .FirstOrDefaultAsync(a =>
                    !a.IsDeleted &&
                    a.CustomerId == loggedUser.Id &&
                    a.AccountId == destinationAccountNumber &&
                    a.IsActive);

            if (origin == null)
            {
                result.Messages.Add("La cuenta de origen no es válida.");
                return result;
            }

            if (destination == null)
            {
                result.Messages.Add("La cuenta de destino no es válida.");
                return result;
            }

            if (origin.Balance < vm.Amount)
            {
                result.Messages.Add("La cuenta de origen no posee fondos suficientes.");
                return result;
            }

            result.Success = true;
            return result;
        }

        public async Task<OperationResult<bool>> ConfirmAsync(CustomerOwnTransferViewModel vm)
        {
            var result = new OperationResult<bool>
            {
                Success = false,
                Data = false
            };

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
            {
                result.Messages.Add("Usuario no autenticado.");
                return result;
            }

            if (vm.OriginAccountNumber == vm.DestinationAccountNumber)
            {
                result.Messages.Add("La cuenta de origen no puede ser igual a la cuenta de destino.");
                return result;
            }

            if (!int.TryParse(vm.OriginAccountNumber, out int originAccountNumber))
            {
                result.Messages.Add("La cuenta de origen no es válida.");
                return result;
            }

            if (!int.TryParse(vm.DestinationAccountNumber, out int destinationAccountNumber))
            {
                result.Messages.Add("La cuenta de destino no es válida.");
                return result;
            }

            var accountRepo = _repositoryFactory.GetRepository<SavingAccount>();
            var transactionRepo = _repositoryFactory.GetRepository<AccountTransaction>();

            var origin = await accountRepo
                .Query()
                .FirstOrDefaultAsync(a =>
                    !a.IsDeleted &&
                    a.CustomerId == loggedUser.Id &&
                    a.AccountId == originAccountNumber &&
                    a.IsActive);

            var destination = await accountRepo
                .Query()
                .FirstOrDefaultAsync(a =>
                    !a.IsDeleted &&
                    a.CustomerId == loggedUser.Id &&
                    a.AccountId == destinationAccountNumber &&
                    a.IsActive);

            if (origin == null)
            {
                result.Messages.Add("La cuenta de origen no es válida.");
                return result;
            }

            if (destination == null)
            {
                result.Messages.Add("La cuenta de destino no es válida.");
                return result;
            }

            if (origin.Balance < vm.Amount)
            {
                result.Messages.Add("La cuenta de origen no posee fondos suficientes.");
                return result;
            }

            origin.Balance -= vm.Amount;
            destination.Balance += vm.Amount;

            await accountRepo.UpdateAsync(origin);
            await accountRepo.UpdateAsync(destination);

            var transaction = new AccountTransaction
            {
                OriginId = origin.Id,
                DestinationAccountId = destination.Id,
                Amount = vm.Amount,
                MovementType = MovementType.Debit,
                Status = TransactionStatus.Approved,
                OperationType = OperationType.BetweenAccounts,
                Origin = origin.AccountId.ToString(),
                Beneficiary = destination.AccountId.ToString(),
                Description = $"Transferencia entre cuentas propias: {origin.AccountId} -> {destination.AccountId}",
                CreatedById = loggedUser.Id!,
                CreatedDate = DateTime.Now,
                IsDeleted = false
            };

            await transactionRepo.AddAsync(transaction);

            result.Success = true;
            result.Data = true;
            return result;
        }
    }
}