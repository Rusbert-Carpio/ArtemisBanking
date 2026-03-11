using ArtemisBanking.Core.Aplication.Dtos.SavingsAccount;
using ArtemisBanking.Core.Aplication.Dtos.User;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels;
using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class SavingsAccountService : ISavingsAccountService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IAuthenticationService _authService;
        private readonly ILogger<SavingsAccountService> _logger;
        private readonly IApplicationUserService _userService;

        public SavingsAccountService(
            IRepositoryFactory repositoryFactory,
            IAuthenticationService authService,
            ILogger<SavingsAccountService> logger,
            IApplicationUserService userService)
        {
            _repositoryFactory = repositoryFactory;
            _authService = authService;
            _logger = logger;
            _userService = userService;
        }

        public async Task<SavingsAccountDto> CreateAsync(SavingsAccountViewModel vm)
        {
            var loggedUser = await GetLoggedUser();

            var repo = _repositoryFactory.GetRepository<SavingAccount>();
            var accountNumber = await GenerateUniqueAccountNumberAsync(repo);

            var account = new SavingAccount
            {
                AccountId = int.Parse(accountNumber),
                CustomerId = vm.CustomerId,
                AdminId =loggedUser.Id,
                Balance = vm.InitialDeposit,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                AccountType = vm.AccountType == "Primary"
                    ? SavingsAccountType.Primary
                    : SavingsAccountType.Secondary,
                Status = SavingsAccountStatus.Active,
                IsDeleted = false,
                CreatedById = loggedUser.Id!,
                CreatedDate = DateTime.UtcNow
            };

            await repo.AddAsync(account);

            var dto = MapToDto(account);
            dto.CustomerFullName = vm.CustomerFullName;
            return dto;
        }

        public async Task<SavingsAccountDto> GetByIdAsync(int id)
        {
            var loggedUser = await GetLoggedUser();

            var repo = _repositoryFactory.GetRepository<SavingAccount>();

            var account = await repo.GetAsync(
                q => q.Include(a => a.IncomingTransactions).Include(a => a.OutgoingTransactions)
                       .Include(a => a.Beneficiaries),
                x => x.Id == id
                     && !x.IsDeleted);

            if (account == null)
                throw new ArgumentException("Cuenta de ahorro no encontrada.");

            var dto = MapToDto(account);

            var customer = await _userService.GetByIdAsync(account.CustomerId);
            dto.CustomerFullName = customer != null
                ? $"{customer.FirstName} {customer.LastName}"
                : null;

            return dto;
        }

        public async Task<List<SavingsAccountDto>> GetByCustomerIdAsync(string customerId)
        {
            var loggedUser = await GetLoggedUser();

            var repo = _repositoryFactory.GetRepository<SavingAccount>();

            var accounts = await repo.GetAllAsync(
                q => q.Include(a => a.IncomingTransactions).Include(a => a.OutgoingTransactions)
                       .OrderByDescending(a => a.CreatedDate),
                x => x.CustomerId.ToString() == customerId
                     && !x.IsDeleted);

            if (accounts == null || !accounts.Any())
            {
                throw new ArgumentException("No se encontraron cuentas para este cliente.");
            }

            return accounts.Select(MapToDto).ToList();
        }

        public async Task UpdateAsync(SavingsAccountViewModel vm)
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<SavingAccount>();

            var account = await repo.GetAsync(
                x => x.Id == vm.Id && !x.IsDeleted);

            if (account == null)
            {
                _logger.LogWarning("User {UserId} - SavingsAccount {AccountId} not found",
                    loggedUser.Id, vm.Id);
                throw new ArgumentException("Cuenta de ahorro no encontrada.");
            }

            // Solo se puede actualizar el depósito adicional agregar fondos
            if (vm.AdditionalDeposit > 0)
                account.Balance += vm.AdditionalDeposit;

            await repo.UpdateAsync(account);
        }

        public async Task CancelAsync(int id)
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<SavingAccount>();

            var account = await repo.GetAsync(
                x => x.Id == id && !x.IsDeleted);

            if (account == null)
                throw new ArgumentException("Cuenta de ahorro no encontrada.");

            if (account.Status == SavingsAccountStatus.Cancelled)
                throw new InvalidOperationException("La cuenta ya está cancelada.");

            // No se puede cancelar la cuenta principal si hay cuentas secundarias activas
            if (account.AccountType == SavingsAccountType.Primary)
            {
                var hasSecondary = (await repo.GetAllAsync(
                    x => x.CustomerId == account.CustomerId
                         && x.AccountType == SavingsAccountType.Secondary
                         && x.Status == SavingsAccountStatus.Active
                         && !x.IsDeleted))
                    .Any();

                if (hasSecondary)
                    throw new InvalidOperationException(
                        "No se puede cancelar la cuenta principal mientras existan cuentas secundarias activas.");
            }

            // Si es secundaria y tiene saldo -> transferir a cuenta principal
            if (account.AccountType == SavingsAccountType.Secondary && account.Balance > 0)
            {
                var primaryAccount = await repo.GetAsync(
                    x => x.CustomerId == account.CustomerId
                         && x.AccountType == SavingsAccountType.Primary
                         && x.Status == SavingsAccountStatus.Active
                         && !x.IsDeleted);

                if (primaryAccount == null)
                    throw new InvalidOperationException("No se encontró la cuenta principal del cliente.");

                primaryAccount.Balance += account.Balance;
                account.Balance = 0;

                await repo.UpdateAsync(primaryAccount);
            }

            account.Status = SavingsAccountStatus.Cancelled;
            account.IsActive = false;
            account.IsDeleted = true;

            await repo.UpdateAsync(account);

            _logger.LogInformation("User {UserId} cancelled savings account {AccountId}",
                loggedUser.Id, id);
        }

        public async Task ChangeStatusAsync(int id)
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<SavingAccount>();

            var account = await repo.GetAsync(
                x => x.Id == id && !x.IsDeleted);

            if (account == null)
                throw new ArgumentException("Cuenta de ahorro no encontrada.");

            if (account.Status == SavingsAccountStatus.Cancelled)
                throw new InvalidOperationException("No se puede cambiar el estado de una cuenta cancelada.");

            account.IsActive = !account.IsActive;
            account.Status = account.IsActive
                ? SavingsAccountStatus.Active
                : SavingsAccountStatus.Inactive;

            await repo.UpdateAsync(account);

        }

        private async Task<string> GenerateUniqueAccountNumberAsync(
            IRepository<SavingAccount> repo)
        {
            var random = new Random();
            string accountNumber;

            do
            {
                // Genera número de 9 dígitos
                accountNumber = random.Next(100_000_000, 999_999_999).ToString();
                var exists = (await repo.GetAllAsync())
                    .Any(a => a.AccountId.ToString() == accountNumber);
                if (!exists) break;
            } while (true);

            return accountNumber;
        }

        private SavingsAccountDto MapToDto(SavingAccount account)
        {
            return new SavingsAccountDto
            {
                Id = account.Id,
                AccountNumber = account.AccountId.ToString(),
                Balance = account.Balance,
                AccountType = account.AccountType.ToString(),
                Status = account.Status.ToString(),
                CustomerId = account.CustomerId.ToString(),
                CreatedById = account.CreatedById,
                CreatedDate = account.CreatedDate,
                HasError = false,
                Errors = []
            };
        }

        private async Task<ApplicationUserDto> GetLoggedUser()
        {
            var user = await _authService.GetLoggedInUserAsync();
            return user;
        }
    }
}