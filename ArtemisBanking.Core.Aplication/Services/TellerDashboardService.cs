using ArtemisBanking.Core.Aplication.Dtos.TellerDTOs;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class TellerDashboardService : ITellerDashboardService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IApplicationUserService _userService;

        public TellerDashboardService(
            IRepositoryFactory repositoryFactory,
            IApplicationUserService userService)
        {
            _repositoryFactory = repositoryFactory;
            _userService = userService;
        }

        public async Task<TellerDashboardDto> GetDashboardAsync()
        {
            var repository = _repositoryFactory.GetRepository<AccountTransaction>();

            var loggedUser = await _userService.GetLoggedUserAsync();

            if (string.IsNullOrWhiteSpace(loggedUser.Id))
                throw new ArgumentException("El usuario logueado es requerido.");

            var userServiceResponse = await _userService.GetByIdAsync(loggedUser.Id);

            if (userServiceResponse == null)
                throw new Exception($"Error al obtener el usuario del repositorio");

            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var baseQuery = repository
                .Query()
                .Where(t => t.CreatedById == loggedUser.Id &&
                            t.CreatedDate >= today &&
                            t.CreatedDate < tomorrow);

            var totalTransactions = await baseQuery.CountAsync();

            var loanPayments = await baseQuery
                .CountAsync(t => t.OperationType == OperationType.LoanPayment);

            var creditCardPayments = await baseQuery
                .CountAsync(t => t.OperationType == OperationType.CreditCardPayment);

            var deposits = await baseQuery
                .CountAsync(t => t.OperationType == OperationType.Deposit);

            var withdrawals = await baseQuery
                .CountAsync(t => t.OperationType == OperationType.Withdrawal);

            return new TellerDashboardDto
            {
                TotalTransactionsToday = totalTransactions,
                LoanPaymentsAmountToday = loanPayments,
                CreditCardPaymentsAmountToday = creditCardPayments,
                TotalPaymentsAmountToday = loanPayments + creditCardPayments,
                DepositsAmountToday = deposits,
                WithdrawalsAmountToday = withdrawals
            };
        }
    }
}