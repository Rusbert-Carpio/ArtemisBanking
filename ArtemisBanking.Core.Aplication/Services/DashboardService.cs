using ArtemisBanking.Core.Aplication.Dtos.Dashboard;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IApplicationUserService _userService;

        public DashboardService(
            IRepositoryFactory repositoryFactory,
            IApplicationUserService userService)
        {
            _repositoryFactory = repositoryFactory;
            _userService = userService;
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var allUsers = await _userService.GetAllAsync();
            var accountRepo = _repositoryFactory.GetRepository<SavingAccount>();
            var loanRepo = _repositoryFactory.GetRepository<Loan>();
            var cardRepo = _repositoryFactory.GetRepository<CreditCard>();

            // Usuarios
            var clients = allUsers.Where(u => u.UserType == "Customer").ToList();
            var tellers = allUsers.Where(u => u.UserType == "Teller").ToList();
            var admins = allUsers.Where(u => u.UserType == "Admin").ToList();

            // Cuentas de Ahorro
            var accounts = await accountRepo.GetAllAsync(
                x => !x.IsDeleted);

            var activeAccounts = accounts
                .Where(a => a.Status == SavingsAccountStatus.Active)
                .ToList();

            // Préstamos
            var loans = await loanRepo.GetAllAsync(
                x => !x.IsDeleted);

            var activeLoans = loans
                .Where(l => l.Status == LoanStatus.Active)
                .ToList();

            var completedLoans = loans
                .Where(l => l.Status == LoanStatus.Completed)
                .ToList();

            // Tarjetas de Crédito
            var cards = await cardRepo.GetAllAsync(
                x => !x.IsDeleted);

            var activeCards = cards
                .Where(c => c.Status == CreditCardStatus.Active)
                .ToList();

            var cancelledCards = cards
                .Where(c => c.Status == CreditCardStatus.Cancelled)
                .ToList();

            // Promedio de deuda del sistema 
            var totalDebt = activeCards.Sum(c => c.CurrentDebit)
                          + activeLoans.Sum(l => l.Capital);

            var uniqueDebtors = activeCards.Select(c => c.CustomerId)
                .Union(activeLoans.Select(l => l.CustomerId))
                .Distinct()
                .Count();

            var averageDebt = uniqueDebtors > 0
                ? Math.Round(totalDebt / uniqueDebtors, 2)
                : 0;

            var transactionRepo = _repositoryFactory.GetRepository<AccountTransaction>();
            var today = DateTime.UtcNow.Date;

            var transactions = await transactionRepo.GetAllAsync(x => !x.IsDeleted);
            var todayTransactions = transactions.Where(t => t.CreatedDate.Date == today).ToList();

            var payments = transactions
                .Where(t => t.OperationType == OperationType.CreditCardPayment
                     || t.OperationType == OperationType.LoanPayment)
                .ToList();
            var todayPayments = payments.Where(t => t.CreatedDate.Date == today).ToList();

            return new DashboardDto
            {
                // Usuarios
                TotalClients = clients.Count,
                TotalTellers = tellers.Count,
                TotalAdmins = admins.Count,
                ActiveClients = clients.Count(u => u.IsActive),
                InactiveClients = clients.Count(u => !u.IsActive),

                // Cuentas de Ahorro
                TotalSavingsAccounts = accounts.Count(),
                ActiveSavingsAccounts = activeAccounts.Count,
                TotalSavingsBalance = activeAccounts.Sum(a => a.Balance),

                // Préstamos
                TotalActiveLoans = activeLoans.Count,
                TotalCompletedLoans = completedLoans.Count,
                TotalLoanCapital = activeLoans.Sum(l => l.Capital),
                AverageClientDebt = averageDebt,

                // Tarjetas de Crédito
                TotalActiveCreditCards = activeCards.Count,
                TotalCancelledCreditCards = cancelledCards.Count,
                TotalCreditDebt = activeCards.Sum(c => c.CurrentDebit),

                TotalTransactions = transactions.Count(),
                TodayTransactions = todayTransactions.Count,
                TotalPayments = payments.Count,
                TodayPayments = todayPayments.Count,
                TotalFinancialProducts = accounts.Count() + loans.Count() + cards.Count(),
            };
        }
    }
}