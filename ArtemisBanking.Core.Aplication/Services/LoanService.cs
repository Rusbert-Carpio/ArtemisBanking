using ArtemisBanking.Core.Aplication.Dtos.Loan;
using ArtemisBanking.Core.Aplication.Dtos.User;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels;
using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class LoanService : ILoanService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IAuthenticationService _authService;
        private readonly IApplicationUserService _userService;
        private readonly IMapper _mapper;

        public LoanService(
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

        public async Task<LoanDto> GetByIdAsync(int id)
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<Loan>();

            var loan = await repo.GetAsync(
                q => q.Include(l => l.Installments),
                x => x.Id == id && !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

            if (loan == null)
                throw new ArgumentException("Préstamo no encontrado.");

            var dto = _mapper.Map<LoanDto>(loan);
            var customer = await _userService.GetByIdAsync(loan.CustomerId);
            dto.CustomerIdentification = customer?.Identification;
            dto.CustomerFullName = customer != null
                ? $"{customer.FirstName} {customer.LastName}"
                : null;

            return dto;
        }

        public async Task<List<LoanDto>> GetAllAsync()
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<Loan>();

            var loans = await repo.GetAllAsync(
                q => q.Include(l => l.Installments)
                       .OrderByDescending(l => l.CreatedDate),
                x => !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

            if (loans == null || !loans.Any())
                throw new ArgumentException("No se encontraron préstamos.");

            var result = new List<LoanDto>();
            foreach (var loan in loans)
            {
                var dto = _mapper.Map<LoanDto>(loan);
                var customer = await _userService.GetByIdAsync(loan.CustomerId);
                dto.CustomerIdentification = customer?.Identification;
                dto.CustomerFullName = customer != null
                    ? $"{customer.FirstName} {customer.LastName}"
                    : null;
                result.Add(dto);
            }

            return result;
        }

        public async Task<List<LoanDto>> GetByCustomerIdAsync(string customerId)
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<Loan>();

            var loans = await repo.GetAllAsync(
                q => q.Include(l => l.Installments)
                       .OrderByDescending(l => l.CreatedDate),
                x => x.CustomerId == customerId && !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

            if (loans == null || !loans.Any())
                throw new ArgumentException("No se encontraron préstamos para este cliente.");

            return _mapper.Map<List<LoanDto>>(loans);
        }

        public async Task<List<LoanInstallmentDto>> GetInstallmentsAsync(int loanId)
        {
            var repo = _repositoryFactory.GetRepository<LoanInstallment>();

            var installments = await repo.GetAllAsync(
                q => q.OrderBy(i => i.DueDate),
                x => x.LoanId == loanId && !x.IsDeleted);

            if (installments == null || !installments.Any())
                throw new ArgumentException("No se encontraron cuotas para este préstamo.");

            return installments
                .Select((inst, index) =>
                {
                    var dto = _mapper.Map<LoanInstallmentDto>(inst);
                    dto.InstallmentNumber = index + 1;
                    return dto;
                })
                .ToList();
        }

        public async Task<HighRiskCheckDto> CheckHighRiskAsync(string customerId, decimal newLoanAmount, decimal interestRate, int termMonths)
        {
            var creditCardRepo = _repositoryFactory.GetRepository<CreditCard>();
            var loanRepo = _repositoryFactory.GetRepository<Loan>();

            var clientCreditCards = await creditCardRepo.GetAllAsync(
                x => x.CustomerId == customerId
                     && x.Status == CreditCardStatus.Active
                     && !x.IsDeleted);

            var clientLoans = await loanRepo.GetAllAsync(
                x => x.CustomerId == customerId
                     && x.Status == LoanStatus.Active
                     && !x.IsDeleted);

            var clientCurrentDebt = clientCreditCards.Sum(c => c.CurrentDebit)
                                  + clientLoans.Sum(l => l.Capital);

            var monthlyPayment = CalculateMonthlyPayment(newLoanAmount, interestRate, termMonths);
            var newLoanTotal = monthlyPayment * termMonths;
            var systemAverage = await CalculateSystemAverageDebtAsync();

            return new HighRiskCheckDto
            {
                ClientCurrentDebt = clientCurrentDebt,
                NewLoanTotal = newLoanTotal,
                SystemAverageDebt = systemAverage,
                IsHighRiskByCurrentDebt = clientCurrentDebt > systemAverage,
                IsHighRiskAfterLoan = (clientCurrentDebt + newLoanTotal) > systemAverage
            };
        }

        public async Task<LoanDto> CreateAsync(LoanViewModel vm)
        {
            var loggedUser = await GetLoggedUser();
            var loanRepo = _repositoryFactory.GetRepository<Loan>();
            var installmentRepo = _repositoryFactory.GetRepository<LoanInstallment>();

            var activeLoans = await loanRepo.GetAllAsync(
                x => x.CustomerId == vm.CustomerId
                     && x.Status == LoanStatus.Active
                     && !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

            if (activeLoans.Any())
                throw new InvalidOperationException("El cliente ya tiene un préstamo activo.");

            var monthlyPayment = CalculateMonthlyPayment(vm.Capital, vm.InterestRate, vm.TermInMonths);
            var loanNumber = await GenerateUniqueLoanNumberAsync(loanRepo);

            var loan = _mapper.Map<Loan>(vm);
            loan.LoanNumber = loanNumber;
            loan.AdminId = loggedUser.Id!;
            loan.MonthlyMayment = monthlyPayment;
            loan.TotalAmountToPay = monthlyPayment * vm.TermInMonths;
            loan.Status = LoanStatus.Active;
            loan.IsDeleted = false;
            loan.CreatedById = loggedUser.Id!;
            loan.CreatedDate = DateTime.UtcNow;

            await loanRepo.AddAsync(loan);

            var installments = GenerateAmortizationSchedule(loan);
            foreach (var installment in installments)
                await installmentRepo.AddAsync(installment);

            return _mapper.Map<LoanDto>(loan);
        }

        public async Task UpdateInterestRateAsync(int loanId, decimal newRate)
        {
            var loggedUser = await GetLoggedUser();
            var loanRepo = _repositoryFactory.GetRepository<Loan>();
            var installmentRepo = _repositoryFactory.GetRepository<LoanInstallment>();

            var loan = await loanRepo.GetAsync(
                q => q.Include(l => l.Installments),
                x => x.Id == loanId && !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

            if (loan == null)
                throw new ArgumentException("Préstamo no encontrado.");

            if (loan.Status == LoanStatus.Completed)
                throw new InvalidOperationException("No se puede modificar un préstamo completado.");

            var pendingInstallments = loan.Installments!
                .Where(i => !i.IsPaid)
                .OrderBy(i => i.DueDate)
                .ToList();

            if (!pendingInstallments.Any())
                throw new InvalidOperationException("No hay cuotas pendientes para recalcular.");

            var lastPaid = loan.Installments!
                .Where(i => i.IsPaid)
                .OrderByDescending(i => i.DueDate)
                .FirstOrDefault();

            var remainingCapital = lastPaid?.BalanceAfter ?? loan.Capital;
            var remainingMonths = pendingInstallments.Count;
            var newMonthlyPayment = CalculateMonthlyPayment(remainingCapital, newRate, remainingMonths);

            var newInstallments = GenerateAmortizationSchedule(new Loan
            {
                Id = loan.Id,
                Capital = remainingCapital,
                InterestRate = newRate,
                TermInMonths = remainingMonths,
                CreatedById = loggedUser.Id!
            }, pendingInstallments.First().DueDate);

            for (int i = 0; i < pendingInstallments.Count; i++)
            {
                pendingInstallments[i].PaymentAmount = newInstallments[i].PaymentAmount;
                pendingInstallments[i].PrincipalPaid = newInstallments[i].PrincipalPaid;
                pendingInstallments[i].InterestPaid = newInstallments[i].InterestPaid;
                pendingInstallments[i].BalanceAfter = newInstallments[i].BalanceAfter;
                await installmentRepo.UpdateAsync(pendingInstallments[i]);
            }

            loan.InterestRate = newRate;
            loan.MonthlyMayment = newMonthlyPayment;
            loan.TotalAmountToPay = (lastPaid != null
                ? loan.Installments!.Where(i => i.IsPaid).Sum(i => i.PaymentAmount)
                : 0) + (newMonthlyPayment * remainingMonths);

            await loanRepo.UpdateAsync(loan);
        }

        public async Task PayInstallmentAsync(int loanId, decimal paymentAmount)
        {
            var loggedUser = await GetLoggedUser();
            var loanRepo = _repositoryFactory.GetRepository<Loan>();
            var installmentRepo = _repositoryFactory.GetRepository<LoanInstallment>();

            var loan = await loanRepo.GetAsync(
                q => q.Include(l => l.Installments),
                x => x.Id == loanId && !x.IsDeleted);

            if (loan == null)
                throw new ArgumentException("Préstamo no encontrado.");

            if (loan.Status == LoanStatus.Completed)
                throw new InvalidOperationException("Este préstamo ya está completado.");

            var pendingInstallments = loan.Installments!
                .Where(i => !i.IsPaid)
                .OrderBy(i => i.DueDate)
                .ToList();

            if (!pendingInstallments.Any())
                throw new InvalidOperationException("No hay cuotas pendientes.");

            var remaining = paymentAmount;

            foreach (var installment in pendingInstallments)
            {
                if (remaining <= 0) break;

                // Calcular mora si está atrasada
                decimal penalty = 0;
                if (installment.IsLate)
                {
                    penalty = Math.Round(installment.PaymentAmount * 0.03m, 2);
                    installment.PenaltyAmount = penalty;
                }

                var totalDue = installment.PaymentAmount + penalty;

                if (remaining >= totalDue)
                {
                    // Pago completo de la cuota
                    installment.IsPaid = true;
                    installment.PaidDate = DateTime.UtcNow;
                    loan.AmountPaid += totalDue;
                    remaining -= totalDue;
                }
                else
                {
                    // Abono parcial — no se marca como pagada
                    // Solo se registra el abono en el préstamo
                    loan.AmountPaid += remaining;
                    remaining = 0;
                }

                await installmentRepo.UpdateAsync(installment);
            }

            // Verificar si el préstamo quedó completamente pagado
            if (loan.AmountPaid >= loan.TotalAmountToPay)
            {
                loan.Status = LoanStatus.Completed;
                loan.AmountPaid = loan.TotalAmountToPay;
            }

            await loanRepo.UpdateAsync(loan);
        }

        // HELPERS

        public decimal CalculateMonthlyPayment(decimal capital, decimal annualRate, int months)
        {
            if (annualRate == 0)
                return capital / months;

            var monthlyRate = annualRate / 100 / 12;
            var factor = (double)(1 + monthlyRate);
            var pow = Math.Pow(factor, months);
            var payment = capital * (decimal)(monthlyRate * (decimal)pow / ((decimal)pow - 1));

            return Math.Round(payment, 2);
        }

        private List<LoanInstallment> GenerateAmortizationSchedule(
            Loan loan, DateTime? startDate = null)
        {
            var installments = new List<LoanInstallment>();
            var balance = loan.Capital;
            var monthlyRate = loan.InterestRate / 100 / 12;
            var monthlyPayment = CalculateMonthlyPayment(loan.Capital, loan.InterestRate, loan.TermInMonths);
            var date = startDate ?? DateTime.UtcNow.AddMonths(1);

            for (int i = 0; i < loan.TermInMonths; i++)
            {
                var interest = Math.Round(balance * monthlyRate, 2);
                var principal = Math.Round(monthlyPayment - interest, 2);

                if (i == loan.TermInMonths - 1)
                    principal = balance;

                balance = Math.Round(balance - principal, 2);

                installments.Add(new LoanInstallment
                {
                    LoanId = loan.Id,
                    DueDate = date.AddMonths(i),
                    PaymentAmount = Math.Round(principal + interest, 2),
                    PrincipalPaid = principal,
                    InterestPaid = interest,
                    BalanceAfter = balance,
                    IsPaid = false,
                    IsLate = false,
                    IsDeleted = false,
                    CreatedById = loan.CreatedById,
                    CreatedDate = DateTime.UtcNow
                });
            }

            return installments;
        }

        private async Task<decimal> CalculateSystemAverageDebtAsync()
        {
            var creditCardRepo = _repositoryFactory.GetRepository<CreditCard>();
            var loanRepo = _repositoryFactory.GetRepository<Loan>();

            var allActiveCards = await creditCardRepo.GetAllAsync(
                x => x.Status == CreditCardStatus.Active && !x.IsDeleted);

            var allActiveLoans = await loanRepo.GetAllAsync(
                x => x.Status == LoanStatus.Active && !x.IsDeleted);

            var totalDebt = allActiveCards.Sum(c => c.CurrentDebit)
                          + allActiveLoans.Sum(l => l.Capital);

            var uniqueClients = allActiveCards.Select(c => c.CustomerId)
                .Union(allActiveLoans.Select(l => l.CustomerId))
                .Distinct()
                .Count();

            return uniqueClients > 10000000
                ? Math.Round(totalDebt / uniqueClients, 2)
                : 10000000;
        }

        private async Task<string> GenerateUniqueLoanNumberAsync(IRepository<Loan> loanRepo)
        {
            var accountRepo = _repositoryFactory.GetRepository<SavingAccount>();
            var random = new Random();
            string loanNumber;

            do
            {
                loanNumber = random.Next(100_000_000, 999_999_999).ToString();

                var existsInLoans = (await loanRepo.GetAllAsync())
                    .Any(l => l.LoanNumber == loanNumber);

                var existsInAccounts = (await accountRepo.GetAllAsync())
                    .Any(a => a.AccountId.ToString() == loanNumber);

                if (!existsInLoans && !existsInAccounts) break;

            } while (true);

            return loanNumber;
        }

        private async Task<ApplicationUserDto> GetLoggedUser()
        {
            return await _authService.GetLoggedInUserAsync();
        }
    }
}