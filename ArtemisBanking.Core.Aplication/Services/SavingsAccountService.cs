using ArtemisBanking.Core.Aplication.Dtos.SavingsAccount;
using ArtemisBanking.Core.Aplication.Dtos.User;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels;
using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class SavingsAccountService : ISavingsAccountService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IAuthenticationService _authService;
        private readonly IApplicationUserService _userService;
        private readonly IMapper _mapper;

        public SavingsAccountService(
            IRepositoryFactory repositoryFactory,
            IAuthenticationService authService,
            IApplicationUserService userService,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _authService = authService;
            _userService = userService;
            _mapper = mapper;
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
                AdminId = loggedUser.Id,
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

            var dto = _mapper.Map<SavingsAccountDto>(account);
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
                     && !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

            if (account == null)
                throw new ArgumentException("Cuenta de ahorro no encontrada.");

            var dto = _mapper.Map<SavingsAccountDto>(account);

            var customer = await _userService.GetByIdAsync(account.CustomerId);
            dto.CustomerIdentification = customer?.Identification;
            dto.CustomerFullName = customer != null
                ? $"{customer.FirstName} {customer.LastName}"
                : null;

            return dto;
        }

        public async Task<List<SavingsAccountDto>> GetAllAsync()
        {
            var repo = _repositoryFactory.GetRepository<SavingAccount>();

            var accounts = await repo.GetAllAsync(
                q => q.OrderByDescending(a => a.CreatedDate),
                x => !x.IsDeleted);

            if (accounts == null || !accounts.Any())
                throw new ArgumentException("No se encontraron cuentas de ahorro.");

            var result = new List<SavingsAccountDto>();
            foreach (var account in accounts)
            {
                var dto = _mapper.Map<SavingsAccountDto>(account);
                var customer = await _userService.GetByIdAsync(account.CustomerId);
                dto.CustomerIdentification = customer?.Identification;
                dto.CustomerFullName = customer != null
                    ? $"{customer.FirstName} {customer.LastName}"
                    : null;
                result.Add(dto);
            }

            return result;
        }

        public async Task<List<SavingsAccountDto>> GetByCustomerIdAsync(string customerId)
        {
            var loggedUser = await GetLoggedUser();

            var repo = _repositoryFactory.GetRepository<SavingAccount>();

            var accounts = await repo.GetAllAsync(
                q => q.Include(a => a.IncomingTransactions).Include(a => a.OutgoingTransactions)
                       .OrderByDescending(a => a.CreatedDate),
                x => x.CustomerId == customerId
                     && !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

            if (accounts == null || !accounts.Any())
            {
                throw new ArgumentException("No se encontraron cuentas para este cliente.");
            }

            return _mapper.Map<List<SavingsAccountDto>>(accounts);
        }

        public async Task UpdateAsync(SavingsAccountViewModel vm)
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<SavingAccount>();

            var account = await repo.GetAsync(
                x => x.Id == vm.Id && !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

            if (account == null)
                throw new ArgumentException("Cuenta de ahorro no encontrada.");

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
                x => x.Id == id && !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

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

                // Guardar saldo antes de transferir
                account.BalanceAtCancellation = account.Balance;
                account.CancelledAt = DateTime.UtcNow;

                primaryAccount.Balance += account.Balance;
                account.Balance = 0;

                await repo.UpdateAsync(primaryAccount);
            }
            else
            {
                // Si no tenía saldo igual guardamos 0 y la fecha
                account.BalanceAtCancellation = 0;
                account.CancelledAt = DateTime.UtcNow;
            }

            account.Status = SavingsAccountStatus.Cancelled;
            account.IsActive = false;

            await repo.UpdateAsync(account);
        }

        public async Task ChangeStatusAsync(int id)
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<SavingAccount>();

            var account = await repo.GetAsync(
                x => x.Id == id && !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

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
            var loanRepo = _repositoryFactory.GetRepository<Loan>();
            var random = new Random();
            string accountNumber;

            do
            {
                accountNumber = random.Next(100_000_000, 999_999_999).ToString();

                var existsInAccounts = (await repo.GetAllAsync())
                    .Any(a => a.AccountId.ToString() == accountNumber);

                var existsInLoans = (await loanRepo.GetAllAsync())
                    .Any(l => l.LoanNumber == accountNumber);

                if (!existsInAccounts && !existsInLoans) break;

            } while (true);

            return accountNumber;
        }


        private async Task<ApplicationUserDto> GetLoggedUser()
        {
            var user = await _authService.GetLoggedInUserAsync();
            return user;
        }
    }
}