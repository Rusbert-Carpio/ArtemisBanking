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
    public class CustomerTransferService : ICustomerTransferService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IAccountTransactionCustomerService _AccountTransactionCustomerService;

        public CustomerTransferService(
            IRepositoryFactory repositoryFactory,
            IApplicationUserService applicationUserService,
            IAccountTransactionCustomerService AccountTransactionCustomerService)
        {
            _repositoryFactory = repositoryFactory;
            _applicationUserService = applicationUserService;
            _AccountTransactionCustomerService = AccountTransactionCustomerService;
        }

        public async Task<CustomerTransferViewModel?> GetCreateViewModelAsync()
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return null;

            var vm = new CustomerTransferViewModel();
            await PopulateOptionsAsync(vm);

            return vm;
        }

        public async Task PopulateOptionsAsync(CustomerTransferViewModel vm)
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
            {
                vm.OriginAccounts = new();
                vm.Beneficiaries = new();
                return;
            }

            var accountRepo = _repositoryFactory.GetRepository<SavingAccount>();
            var beneficiaryRepo = _repositoryFactory.GetRepository<Beneficiary>();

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

            var beneficiaries = await beneficiaryRepo
                .Query()
                .Where(b => !b.IsDeleted && b.CustomerId == loggedUser.Id)
                .OrderByDescending(b => b.CreatedDate)
                .ToListAsync();

            var beneficiaryAccountIds = beneficiaries
                .Select(b => b.BeneficiaryAccountId)
                .Distinct()
                .ToList();

            var beneficiaryAccounts = await accountRepo
                .Query()
                .Where(a => !a.IsDeleted && beneficiaryAccountIds.Contains(a.Id))
                .ToListAsync();

            var users = await _applicationUserService.GetAllAsync();

            vm.Beneficiaries = beneficiaries
                .Select(b =>
                {
                    var account = beneficiaryAccounts.FirstOrDefault(a => a.Id == b.BeneficiaryAccountId);
                    var owner = account != null
                        ? users.FirstOrDefault(u => u.Id == account.CustomerId)
                        : null;

                    return new SelectListItem
                    {
                        Value = b.Id.ToString(),
                        Text = account != null
                            ? $"{account.AccountId} - {(owner?.FullName ?? "Titular no disponible")}"
                            : $"Beneficiario #{b.Id}"
                    };
                })
                .ToList();
        }

        public async Task<OperationResult<CustomerTransferViewModel>> ValidateAsync(CustomerTransferViewModel vm)
        {
            var result = new OperationResult<CustomerTransferViewModel>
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

            var beneficiaryData = await GetSelectedBeneficiaryAsync(loggedUser.Id, vm.BeneficiaryId);

            if (beneficiaryData == null)
            {
                result.Messages.Add("Debes seleccionar un beneficiario válido.");
                return result;
            }

            var beneficiary = beneficiaryData.Value;

            var dto = new TransferToThirdPartyDto
            {
                OriginAccountNumber = vm.OriginAccountNumber,
                DestinationAccountNumber = beneficiary.AccountNumber.ToString(),
                Amount = vm.Amount,
                TellerId = loggedUser.Id!
            };

            var validation = await _AccountTransactionCustomerService.ValidateThirdPartyTransfer(dto);

            if (!validation.Success || validation.Data == null)
            {
                result.Messages.AddRange(validation.Messages);
                return result;
            }

            vm.DestinationAccountNumber = beneficiary.AccountNumber.ToString();
            vm.BeneficiaryName = validation.Data.DestinationAccountHolder;

            result.Success = true;
            result.Data = vm;
            return result;
        }

        public async Task<OperationResult<bool>> ConfirmAsync(CustomerTransferViewModel vm)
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

        private async Task<(int AccountNumber, string FullName)?> GetSelectedBeneficiaryAsync(string customerId, int beneficiaryId)
        {
            var beneficiaryRepo = _repositoryFactory.GetRepository<Beneficiary>();
            var accountRepo = _repositoryFactory.GetRepository<SavingAccount>();

            var beneficiary = await beneficiaryRepo
                .Query()
                .FirstOrDefaultAsync(b => !b.IsDeleted && b.CustomerId == customerId && b.Id == beneficiaryId);

            if (beneficiary == null)
                return null;

            var account = await accountRepo
                .Query()
                .FirstOrDefaultAsync(a => !a.IsDeleted && a.Id == beneficiary.BeneficiaryAccountId);

            if (account == null)
                return null;

            var owner = await _applicationUserService.GetByIdAsync(account.CustomerId);

            return (account.AccountId, owner.FullName);
        }
    }
}