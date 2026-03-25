using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class CustomerDashboardService : ICustomerDashboardService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IApplicationUserService _applicationUserService;

        public CustomerDashboardService(
            IRepositoryFactory repositoryFactory,
            IApplicationUserService applicationUserService)
        {
            _repositoryFactory = repositoryFactory;
            _applicationUserService = applicationUserService;
        }

        public async Task<CustomerDashboardViewModel?> GetDashboardAsync()
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return null;

            var customerId = loggedUser.Id;

            var savingAccountRepo = _repositoryFactory.GetRepository<SavingAccount>();
            var loanRepo = _repositoryFactory.GetRepository<Loan>();
            var installmentRepo = _repositoryFactory.GetRepository<LoanInstallment>();
            var creditCardRepo = _repositoryFactory.GetRepository<CreditCard>();

            var accounts = await savingAccountRepo.GetAllAsync();
            var loans = await loanRepo.GetAllAsync();
            var installments = await installmentRepo.GetAllAsync();
            var creditCards = await creditCardRepo.GetAllAsync();

            var customerAccounts = accounts
                .Where(a => !a.IsDeleted && a.CustomerId == customerId)
                .OrderBy(a => a.AccountType == Core.Domain.Common.Enum.SavingsAccountType.Primary ? 0 : 1)
                .ThenByDescending(a => a.Balance)
                .Select(a => new CustomerSavingAccountViewModel
                {
                    Id = a.Id,
                    AccountId = a.AccountId,
                    Balance = a.Balance,
                    AccountType = a.AccountType.ToString(),
                    Status = a.Status.ToString(),
                    IsActive = a.IsActive
                })
                .ToList();

            var customerLoans = loans
                .Where(l => !l.IsDeleted && l.CustomerId == customerId)
                .Select(l =>
                {
                    var loanInstallments = installments
                        .Where(i => !i.IsDeleted && i.LoanId == l.Id)
                        .ToList();

                    var totalInstallments = loanInstallments.Count;
                    var paidInstallments = loanInstallments.Count(i => i.IsPaid);
                    var pendingAmount = loanInstallments
                        .Where(i => !i.IsPaid)
                        .Sum(i => i.PaymentAmount);

                    var isOverdue = loanInstallments.Any(i => !i.IsPaid && i.DueDate < DateTime.Now);

                    return new CustomerLoanViewModel
                    {
                        Id = l.Id,
                        LoanNumber = l.LoanNumber,
                        Capital = l.Capital,
                        MonthlyMayment = l.MonthlyMayment,
                        TermInMonths = l.TermInMonths,
                        InterestRate = l.InterestRate,
                        TotalAmountToPay = l.TotalAmountToPay,
                        Status = l.Status.ToString(),
                        TotalInstallments = totalInstallments,
                        PaidInstallments = paidInstallments,
                        PendingAmount = pendingAmount,
                        IsOverdue = isOverdue
                    };
                })
                .ToList();

            var customerCreditCards = creditCards
                .Where(c => !c.IsDeleted && c.CustomerId == customerId)
                .Select(c => new CustomerCreditCardViewModel
                {
                    Id = c.Id,
                    CardNumber = c.CardNumber,
                    CreditLimit = c.CreditLimit,
                    CurrentDebit = c.CurrentDebit,
                    ExpirationDate = c.ExpirationDate
                })
                .ToList();

            return new CustomerDashboardViewModel
            {
                SavingAccounts = customerAccounts,
                Loans = customerLoans,
                CreditCards = customerCreditCards
            };
        }

        public async Task<CustomerAccountDetailViewModel?> GetAccountDetailAsync(int savingAccountId)
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return null;

            var customerId = loggedUser.Id;
            var dashboard = await GetDashboardAsync();

            if (dashboard == null)
                return null;

            var account = dashboard.SavingAccounts.FirstOrDefault(x => x.Id == savingAccountId);

            if (account == null)
                return null;

            var transactions = await GetAccountTransactionsAsync(savingAccountId, customerId);

            return new CustomerAccountDetailViewModel
            {
                Account = account,
                Transactions = transactions
            };
        }

        public async Task<CustomerLoanDetailViewModel?> GetLoanDetailAsync(int loanId)
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return null;

            var customerId = loggedUser.Id;
            var dashboard = await GetDashboardAsync();

            if (dashboard == null)
                return null;

            var loan = dashboard.Loans.FirstOrDefault(x => x.Id == loanId);

            if (loan == null)
                return null;

            var installments = await GetLoanInstallmentsAsync(loanId, customerId);

            return new CustomerLoanDetailViewModel
            {
                Loan = loan,
                Installments = installments
            };
        }

        public async Task<CustomerCreditCardDetailViewModel?> GetCreditCardDetailAsync(int creditCardId)
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return null;

            var customerId = loggedUser.Id;
            var dashboard = await GetDashboardAsync();

            if (dashboard == null)
                return null;

            var creditCard = dashboard.CreditCards.FirstOrDefault(x => x.Id == creditCardId);

            if (creditCard == null)
                return null;

            var transactions = await GetCreditCardTransactionsAsync(creditCardId, customerId);

            return new CustomerCreditCardDetailViewModel
            {
                CreditCard = creditCard,
                Transactions = transactions
            };
        }

        private async Task<List<CustomerAccountTransactionViewModel>> GetAccountTransactionsAsync(int savingAccountId, string customerId)
        {
            var accountRepo = _repositoryFactory.GetRepository<SavingAccount>();
            var transactionRepo = _repositoryFactory.GetRepository<AccountTransaction>();

            var accounts = await accountRepo.GetAllAsync();
            var transactions = await transactionRepo.GetAllAsync();

            var account = accounts.FirstOrDefault(a =>
                a.Id == savingAccountId &&
                a.CustomerId == customerId &&
                !a.IsDeleted);

            if (account == null)
                return new List<CustomerAccountTransactionViewModel>();

            return transactions
                .Where(t =>
                    !t.IsDeleted &&
                    (
                        (t.OriginId == savingAccountId && t.MovementType == Core.Domain.Common.Enum.MovementType.Debit) ||
                        (t.DestinationAccountId == savingAccountId && t.MovementType == Core.Domain.Common.Enum.MovementType.Credit)
                    ))
                .OrderByDescending(t => t.CreatedDate)
                .Select(t => new CustomerAccountTransactionViewModel
                {
                    Date = t.CreatedDate,
                    Amount = t.Amount,
                    TransactionType = t.OperationType.ToString(),
                    Status = t.Status.ToString(),
                    OriginAccount = t.Origin ?? string.Empty,
                    DestinationAccount = t.Beneficiary ?? string.Empty
                })
                .ToList();
        }

        private async Task<List<CustomerLoanInstallmentViewModel>> GetLoanInstallmentsAsync(int loanId, string customerId)
        {
            var loanRepo = _repositoryFactory.GetRepository<Loan>();
            var installmentRepo = _repositoryFactory.GetRepository<LoanInstallment>();

            var loans = await loanRepo.GetAllAsync();
            var installments = await installmentRepo.GetAllAsync();

            var loan = loans.FirstOrDefault(l =>
                l.Id == loanId &&
                l.CustomerId == customerId &&
                !l.IsDeleted);

            if (loan == null)
                return new List<CustomerLoanInstallmentViewModel>();

            return installments
                .Where(i => !i.IsDeleted && i.LoanId == loanId)
                .OrderBy(i => i.DueDate)
                .Select(i => new CustomerLoanInstallmentViewModel
                {
                    DueDate = i.DueDate,
                    PaymentAmount = i.PaymentAmount,
                    PrincipalPaid = i.PrincipalPaid,
                    InterestPaid = i.InterestPaid,
                    BalanceAfter = i.BalanceAfter,
                    IsLate = i.IsLate,
                    IsPaid = i.IsPaid
                })
                .ToList();
        }

        private async Task<List<CustomerCreditCardTransactionViewModel>> GetCreditCardTransactionsAsync(int creditCardId, string customerId)
        {
            var creditCardRepo = _repositoryFactory.GetRepository<CreditCard>();
            var transactionRepo = _repositoryFactory.GetRepository<CreditCardTransaction>();

            var cards = await creditCardRepo.GetAllAsync();
            var transactions = await transactionRepo.GetAllAsync();

            var card = cards.FirstOrDefault(c =>
                c.Id == creditCardId &&
                c.CustomerId == customerId &&
                !c.IsDeleted);

            if (card == null)
                return new List<CustomerCreditCardTransactionViewModel>();

            return transactions
                .Where(t => !t.IsDeleted && t.CreditIdentification == creditCardId)
                .OrderByDescending(t => t.CreatedDate)
                .Select(t => new CustomerCreditCardTransactionViewModel
                {
                    Date = t.CreatedDate,
                    Amount = t.Amount,
                    Commerce = t.Commerce,
                    Type = t.Type!.ToString(),
                    Status = t.Status!.ToString()
                })
                .ToList();
        }
    }
}