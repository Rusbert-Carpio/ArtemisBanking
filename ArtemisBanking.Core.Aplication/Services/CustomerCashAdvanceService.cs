using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class CustomerCashAdvanceService : ICustomerCashAdvanceService
    {
        private const decimal CashAdvanceInterestRate = 6.25m;

        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IAccountTransactionCustomerService _AccountTransactionCustomerService;

        public CustomerCashAdvanceService(
            IRepositoryFactory repositoryFactory,
            IApplicationUserService applicationUserService,
            IAccountTransactionCustomerService AccountTransactionCustomerService)
        {
            _repositoryFactory = repositoryFactory;
            _applicationUserService = applicationUserService;
            _AccountTransactionCustomerService = AccountTransactionCustomerService;
        }

        public async Task<CustomerCashAdvanceViewModel?> GetCreateViewModelAsync()
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return null;

            var vm = new CustomerCashAdvanceViewModel();
            await PopulateOptionsAsync(vm);

            return vm;
        }

        public async Task PopulateOptionsAsync(CustomerCashAdvanceViewModel vm)
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
            {
                vm.DestinationAccounts = new();
                vm.CreditCards = new();
                return;
            }

            var accountRepo = _repositoryFactory.GetRepository<SavingAccount>();
            var creditCardRepo = _repositoryFactory.GetRepository<CreditCard>();

            var accounts = await accountRepo
                .Query()
                .Where(a => !a.IsDeleted && a.CustomerId == loggedUser.Id && a.IsActive)
                .OrderBy(a => a.AccountId)
                .ToListAsync();

            vm.DestinationAccounts = accounts
                .Select(a => new SelectListItem
                {
                    Value = a.AccountId.ToString(),
                    Text = $"{a.AccountId} - Balance: {a.Balance:C}"
                })
                .ToList();

            var cards = await creditCardRepo
                .Query()
                .Where(c => !c.IsDeleted && c.CustomerId == loggedUser.Id)
                .OrderBy(c => c.CardNumber)
                .ToListAsync();

            vm.CreditCards = cards
                .Select(c => new SelectListItem
                {
                    Value = c.CardNumber,
                    Text = $"{c.CardNumber} - Límite: {c.CreditLimit:C} - Deuda: {c.CurrentDebit:C}"
                })
                .ToList();
        }

        public async Task<OperationResult<CustomerCashAdvanceViewModel>> ValidateAsync(CustomerCashAdvanceViewModel vm)
        {
            var result = new OperationResult<CustomerCashAdvanceViewModel>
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

            var creditCardRepo = _repositoryFactory.GetRepository<CreditCard>();

            var card = await creditCardRepo
                .Query()
                .FirstOrDefaultAsync(c =>
                    !c.IsDeleted &&
                    c.CustomerId == loggedUser.Id &&
                    c.CardNumber == vm.CreditCardNumber);

            if (card == null)
            {
                result.Messages.Add("La tarjeta seleccionada no es válida.");
                return result;
            }

            var dto = new CashAdvanceDto
            {
                DestinationAccountNumber = vm.DestinationAccountNumber,
                CreditCardNumber = vm.CreditCardNumber,
                Amount = vm.Amount,
                TellerId = loggedUser.Id!
            };

            var validation = await _AccountTransactionCustomerService.ValidateCashAdvanceAsync(dto);

            if (!validation.Success || validation.Data == null)
            {
                result.Messages.AddRange(validation.Messages);
                return result;
            }

            vm.CurrentDebit = card.CurrentDebit;
            vm.CreditLimit = card.CreditLimit;
            vm.InterestRateApplied = validation.Data.InterestRateApplied;
            vm.TotalDebtAfterAdvance = card.CurrentDebit + validation.Data.TotalChargedToCard;

            result.Success = true;
            result.Data = vm;
            return result;
        }

        public async Task<OperationResult<bool>> ConfirmAsync(CustomerCashAdvanceViewModel vm)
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

            var dto = new CashAdvanceDto
            {
                DestinationAccountNumber = vm.DestinationAccountNumber,
                CreditCardNumber = vm.CreditCardNumber,
                Amount = vm.Amount,
                TellerId = loggedUser.Id!
            };

            return await _AccountTransactionCustomerService.ProcessCashAdvanceAsync(dto);
        }
    }
}