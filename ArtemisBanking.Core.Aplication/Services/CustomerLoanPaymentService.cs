using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.Loan;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class CustomerLoanPaymentService : ICustomerLoanPaymentService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IAccountTransactionCustomerService _AccountTransactionCustomerService;

        public CustomerLoanPaymentService(
            IRepositoryFactory repositoryFactory,
            IApplicationUserService applicationUserService,
            IAccountTransactionCustomerService AccountTransactionCustomerService)
        {
            _repositoryFactory = repositoryFactory;
            _applicationUserService = applicationUserService;
            _AccountTransactionCustomerService = AccountTransactionCustomerService;
        }

        public async Task<CustomerLoanPaymentViewModel?> GetCreateViewModelAsync()
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return null;

            var vm = new CustomerLoanPaymentViewModel();
            await PopulateOptionsAsync(vm);

            return vm;
        }

        public async Task PopulateOptionsAsync(CustomerLoanPaymentViewModel vm)
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
            {
                vm.OriginAccounts = new();
                vm.Loans = new();
                return;
            }

            var accountRepo = _repositoryFactory.GetRepository<SavingAccount>();
            var loanRepo = _repositoryFactory.GetRepository<Loan>();

            var accounts = await accountRepo
                .Query()
                .Where(a => !a.IsDeleted && a.CustomerId == loggedUser.Id && a.IsActive)
                .OrderBy(a => a.AccountId)
                .ToListAsync();

            vm.OriginAccounts = accounts
                .Select(a => new SelectListItem
                {
                    Value = a.AccountId.ToString(),
                    Text = $"{a.AccountId} - Balance: {a.Balance:C}"
                })
                .ToList();

            var loans = await loanRepo
                .Query()
                .Where(l => !l.IsDeleted && l.CustomerId == loggedUser.Id)
                .OrderBy(l => l.LoanNumber)
                .ToListAsync();

            vm.Loans = loans
                .Select(l => new SelectListItem
                {
                    Value = l.LoanNumber,
                    Text = $"{l.LoanNumber} - Cuota: {l.MonthlyMayment:C}"
                })
                .ToList();
        }

        public async Task<OperationResult<CustomerLoanPaymentViewModel>> ValidateAsync(CustomerLoanPaymentViewModel vm)
        {
            var result = new OperationResult<CustomerLoanPaymentViewModel>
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

            var loanRepo = _repositoryFactory.GetRepository<Loan>();

            var loan = await loanRepo
                .Query()
                .FirstOrDefaultAsync(l =>
                    !l.IsDeleted &&
                    l.CustomerId == loggedUser.Id &&
                    l.LoanNumber == vm.LoanNumber);

            if (loan == null)
            {
                result.Messages.Add("El préstamo seleccionado no es válido.");
                return result;
            }

            var dto = new PayLoanInstallmentDto
            {
                OriginAccountNumber = vm.OriginAccountNumber,
                loanNumber = vm.LoanNumber,
                amount = vm.Amount,
                TellerId = loggedUser.Id!
            };

            var validation = await _AccountTransactionCustomerService.ValidateLoanPayment(dto);

            if (!validation.Success || validation.Data == null)
            {
                result.Messages.AddRange(validation.Messages);
                return result;
            }

            vm.Capital = loan.Capital;
            vm.MonthlyMayment = loan.MonthlyMayment;
            vm.TermInMonths = loan.TermInMonths;
            vm.InterestRate = loan.InterestRate;
            vm.TotalAmountToPay = loan.TotalAmountToPay;
            vm.LoanStatus = loan.Status.ToString();

            result.Success = true;
            result.Data = vm;
            return result;
        }

        public async Task<OperationResult<bool>> ConfirmAsync(CustomerLoanPaymentViewModel vm)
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

            var dto = new PayLoanInstallmentDto
            {
                OriginAccountNumber = vm.OriginAccountNumber,
                loanNumber = vm.LoanNumber,
                amount = vm.Amount,
                TellerId = loggedUser.Id!
            };

            return await _AccountTransactionCustomerService.PayLoanAsync(dto);
        }
    }
}