using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class BeneficiaryService : IBeneficiaryService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IApplicationUserService _applicationUserService;

        public BeneficiaryService(
            IRepositoryFactory repositoryFactory,
            IApplicationUserService applicationUserService)
        {
            _repositoryFactory = repositoryFactory;
            _applicationUserService = applicationUserService;
        }

        public async Task<List<CustomerBeneficiaryViewModel>?> GetAllAsync()
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return null;

            var customerId = loggedUser.Id;

            var beneficiaryRepo = _repositoryFactory.GetRepository<Beneficiary>();
            var accountRepo = _repositoryFactory.GetRepository<SavingAccount>();

            var beneficiaries = await beneficiaryRepo
                .Query()
                .Where(b => !b.IsDeleted && b.CustomerId == customerId)
                .OrderByDescending(b => b.CreatedDate)
                .ToListAsync();

            var accountIds = beneficiaries
                .Select(b => b.BeneficiaryAccountId)
                .Distinct()
                .ToList();

            var accounts = await accountRepo
                .Query()
                .Where(a => !a.IsDeleted && accountIds.Contains(a.Id))
                .ToListAsync();

            var users = await _applicationUserService.GetAllAsync();

            var result = beneficiaries
                .Select(b =>
                {
                    var account = accounts.FirstOrDefault(a => a.Id == b.BeneficiaryAccountId);
                    var owner = account != null
                        ? users.FirstOrDefault(u => u.Id == account.CustomerId)
                        : null;

                    return new CustomerBeneficiaryViewModel
                    {
                        Id = b.Id,
                        BeneficiaryAccountId = b.BeneficiaryAccountId,
                        AccountNumber = account?.AccountId ?? 0,
                        BeneficiaryFullName = owner != null
                            ? owner.FullName
                            : "Titular no disponible",
                        CreatedAt = b.CreatedAt
                    };
                })
                .ToList();

            return result;
        }

        public async Task<SaveBeneficiaryViewModel?> GetCreateViewModelAsync()
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return null;

            return new SaveBeneficiaryViewModel();
        }

        public async Task<string?> AddAsync(SaveBeneficiaryViewModel vm)
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return "Usuario no autenticado.";

            var customerId = loggedUser.Id;

            var beneficiaryRepo = _repositoryFactory.GetRepository<Beneficiary>();
            var accountRepo = _repositoryFactory.GetRepository<SavingAccount>();

            if (string.IsNullOrWhiteSpace(vm.BeneficiaryAccountNumber))
                return "Debes ingresar un número de cuenta.";

            if (!int.TryParse(vm.BeneficiaryAccountNumber.Trim(), out int accountNumber))
                return "El número de cuenta no es válido.";

            var account = await accountRepo
                .Query()
                .FirstOrDefaultAsync(a => !a.IsDeleted && a.AccountId == accountNumber);

            if (account == null)
                return "La cuenta ingresada no existe.";

            if (!account.IsActive)
                return "La cuenta ingresada está inactiva.";

            if (account.CustomerId == customerId)
                return "No puedes agregar una cuenta propia como beneficiario.";

            var alreadyExists = await beneficiaryRepo
                .Query()
                .AnyAsync(b =>
                    !b.IsDeleted &&
                    b.CustomerId == customerId &&
                    b.BeneficiaryAccountId == account.Id);

            if (alreadyExists)
                return "Este beneficiario ya está registrado en tu lista.";

            var beneficiary = new Beneficiary
            {
                CustomerId = customerId,
                BeneficiaryAccountId = account.Id,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false,
                CreatedById = customerId,
                CreatedDate = DateTime.UtcNow
            };

            await beneficiaryRepo.AddAsync(beneficiary);

            return null;
        }

        public async Task<bool?> DeleteAsync(int id)
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return null;

            var customerId = loggedUser.Id;

            var beneficiaryRepo = _repositoryFactory.GetRepository<Beneficiary>();

            var beneficiary = await beneficiaryRepo
                .Query()
                .FirstOrDefaultAsync(b =>
                    !b.IsDeleted &&
                    b.Id == id &&
                    b.CustomerId == customerId);

            if (beneficiary == null)
                return false;

            beneficiary.IsDeleted = true;
            await beneficiaryRepo.UpdateAsync(beneficiary);

            return true;
        }
    }
}