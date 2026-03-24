using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CashTransaction;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.Loan;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.TransferToThird;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class AccountTransactionCustomerService : IAccountTransactionCustomerService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IApplicationUserService _userService;
        private readonly ILogger<AccountTransactionCustomerService> _logger;
        public AccountTransactionCustomerService(IRepositoryFactory repositoryFactory,
            ILogger<AccountTransactionCustomerService> logger,
            IApplicationUserService userService)
        {
            _repositoryFactory = repositoryFactory;
            _logger = logger;
            _userService = userService;
        }

        #region Teller Functions

        #region Deposit

        public async Task<OperationResult<ConfirmTransactionDto>> ValidateDeposit(CashTransactionDto dto)
        {
            OperationResult<ConfirmTransactionDto> response = new();
            try
            {
                #region Model Validations


                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.AccountNumber));

                if (account == null)
                {
                    response.Success = false;
                    response.Messages.Add("Origin account doesn't exist.");
                    return response;
                }

                if (!account.IsActive)
                {
                    response.Success = false;
                    response.Messages.Add("Origin account is Inactive.");
                    return response;
                }

                // Validate amount
                if (dto.Amount == 0)
                {
                    response.Success = false;
                    response.Messages.Add("Amount is not valid");
                    return response;
                }

                #endregion

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                response.Success = false;
                response.Messages.Add("Error inesperado");
                return response;
            }
        }
        public async Task<OperationResult<bool>> Deposit(CashTransactionDto dto)
        {
            OperationResult<bool> response = new();
            try
            {

                #region Model Validations

                var depositValidations = await ValidateDeposit(dto);

                if (!depositValidations.Success)
                {
                    response.Success = depositValidations.Success;
                    response.Messages = depositValidations.Messages;
                    return response;
                }

                #endregion

                #region Transaction Process

                var _transactionRepository = _repositoryFactory.GetRepository<AccountTransaction>();
                var _accountRepository = _repositoryFactory.GetRepository<SavingAccount>();

                var account = await _accountRepository
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.AccountNumber));

                if (account == null)
                {
                    response.Success = false;
                    response.Messages.Add("El número de cuenta no es válido");
                    return response;
                }

                // Add Amount
                account.Balance += dto.Amount;

                // Update Account with new balance
                await _accountRepository.UpdateAsync(account);

                // Create Entity
                var transaction = new AccountTransaction
                {
                    Status = TransactionStatus.Approved,
                    Amount = dto.Amount,
                    CreatedDate = DateTime.Now,
                    MovementType = MovementType.Credit,
                    OperationType = OperationType.Deposit,
                    Origin = "Deposito",
                    Beneficiary = dto.AccountNumber,
                    CreatedById = dto.TellerId
                };

                // Save Transaction
                await SaveTransactionAsync(transaction);

                #endregion

                #region Send Email

                // LOGICA DE ENVIAR EMAIL

                #endregion

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                response.Success = false;
                response.Messages.Add("Error inesperado");
                return response;
            }
        }

        #endregion

        #region Withdraw

        public async Task<OperationResult<ConfirmTransactionDto>> ValidateWithdraw(CashTransactionDto dto)
        {
            OperationResult<ConfirmTransactionDto> response = new();
            try
            {

                #region Model Validations

                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.AccountNumber));

                if (account == null)
                {
                    response.Success = false;
                    response.Messages.Add("El número de cuenta no es válido");
                    return response;
                }

                if (!account.IsActive)
                {
                    response.Success = false;
                    response.Messages.Add("La cuenta está inactiva.");
                    return response;
                }

                // Validate Balance
                if (account.Balance < dto.Amount)
                {
                    response.Success = false;
                    response.Messages.Add("El importe excede el saldo de la cuenta.");
                    return response;
                }

                // Validate amount
                if (dto.Amount == 0)
                {
                    response.Success = false;
                    response.Messages.Add("El importe no es válido");
                    return response;
                }

                #endregion

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                response.Success = false;
                response.Messages.Add("Error inesparado");
                return response;
            }
        }

        public async Task<OperationResult<bool>> Withdraw(CashTransactionDto dto)
        {
            OperationResult<bool> response = new();
            try
            {

                #region Model Validations

                var withDrawValidation = await ValidateWithdraw(dto);

                if (!withDrawValidation.Success || withDrawValidation.Data == null)
                {
                    response.Success = withDrawValidation.Success;
                    response.Messages = withDrawValidation.Messages;
                    return response;
                }

                #endregion

                #region Transaction Process

                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                     .Query()
                     .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.AccountNumber));


                // Add Amount
                account!.Balance -= dto.Amount;

                // Update Account with new balance
                await _repositoryFactory.GetRepository<SavingAccount>().UpdateAsync(account);

                // Create Entity
                var transaction = new AccountTransaction
                {
                    Status = TransactionStatus.Approved,
                    Amount = dto.Amount,
                    CreatedDate = DateTime.Now,
                    MovementType = MovementType.Debit,
                    OperationType = OperationType.Withdrawal,
                    Origin = dto.AccountNumber,
                    Beneficiary = "Retiro",
                    CreatedById = dto.TellerId
                };

                // Save Transaction
                await SaveTransactionAsync(transaction);

                #endregion

                #region Send Email

                // LOGICA DE ENVIAR EMAIL

                #endregion

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                response.Success = false;
                response.Messages.Add("Error inesperado");
                return response;
            }
        }

        #endregion

        #region CreditCardPayment

        public async Task<OperationResult<CashAdvanceConfirmationDto>> ValidateCashAdvanceAsync(CashAdvanceDto dto)
        {
            OperationResult<CashAdvanceConfirmationDto> response = new();

            try
            {
                const decimal interestRate = 6.25m;

                var card = await _repositoryFactory.GetRepository<CreditCard>()
                    .Query()
                    .FirstOrDefaultAsync(c => c.CardNumber == dto.CreditCardNumber);

                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(a => a.AccountId == int.Parse(dto.DestinationAccountNumber));

                if (card == null)
                {
                    response.Success = false;
                    response.Messages.Add("La tarjeta de crédito no existe.");
                    return response;
                }

                if (card.Status != CreditCardStatus.Active)
                {
                    response.Success = false;
                    response.Messages.Add("La tarjeta de crédito no está activa.");
                    return response;
                }

                if (account == null)
                {
                    response.Success = false;
                    response.Messages.Add("La cuenta destino no existe.");
                    return response;
                }

                if (!account.IsActive)
                {
                    response.Success = false;
                    response.Messages.Add("La cuenta destino no está activa.");
                    return response;
                }

                if (dto.Amount <= 0)
                {
                    response.Success = false;
                    response.Messages.Add("El monto debe ser mayor que cero.");
                    return response;
                }

                var availableCredit = card.CreditLimit - card.CurrentDebit;
                var interestAmount = dto.Amount * (interestRate / 100m);
                var totalChargedToCard = dto.Amount + interestAmount;

                if (totalChargedToCard > availableCredit)
                {
                    response.Success = false;
                    response.Messages.Add("El monto solicitado más el interés excede el crédito disponible de la tarjeta.");
                    return response;
                }

                var customer = await _userService.GetByIdAsync(card.CustomerId);

                response.Success = true;
                response.Data = new CashAdvanceConfirmationDto
                {
                    CardHolderName = customer == null
                        ? "Usuario no encontrado"
                        : customer.FullName,
                    DestinationAccountNumber = dto.DestinationAccountNumber,
                    AvailableCredit = availableCredit,
                    AmountToAdvance = dto.Amount,
                    InterestRateApplied = interestRate,
                    InterestAmount = interestAmount,
                    TotalChargedToCard = totalChargedToCard
                };

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                response.Success = false;
                response.Messages.Add("Error inesperado al validar el avance de efectivo.");
                return response;
            }
        }
        public async Task<OperationResult<bool>> ProcessCashAdvanceAsync(CashAdvanceDto dto)
        {
            OperationResult<bool> response = new();

            try
            {
                var validation = await ValidateCashAdvanceAsync(dto);

                if (!validation.Success || validation.Data == null)
                {
                    response.Success = validation.Success;
                    response.Messages = validation.Messages;
                    return response;
                }

                var card = await _repositoryFactory.GetRepository<CreditCard>()
                    .Query()
                    .FirstOrDefaultAsync(c => c.CardNumber == dto.CreditCardNumber);

                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(a => a.AccountId == int.Parse(dto.DestinationAccountNumber));

                if (card == null || account == null)
                {
                    response.Success = false;
                    response.Messages.Add("No fue posible encontrar la tarjeta o la cuenta destino.");
                    return response;
                }

                var interestAmount = validation.Data.InterestAmount;
                var totalChargedToCard = validation.Data.TotalChargedToCard;

                card.CurrentDebit += totalChargedToCard;
                account.Balance += dto.Amount;

                await _repositoryFactory.GetRepository<CreditCard>().UpdateAsync(card);
                await _repositoryFactory.GetRepository<SavingAccount>().UpdateAsync(account);

                AccountTransaction transaction = new()
                {
                    CreditCardId = card.Id,
                    DestinationAccountId = account.Id,
                    Amount = dto.Amount,
                    MovementType = MovementType.Credit,
                    OperationType = OperationType.CashAdvance,
                    Origin = dto.CreditCardNumber,
                    Beneficiary = dto.DestinationAccountNumber,
                    Description = $"Avance de efectivo por {dto.Amount:C} con interés de {interestAmount:C}",
                    CreatedDate = DateTime.Now,
                    Status = TransactionStatus.Approved,
                    CreatedById = dto.TellerId,
                    IsDeleted = false
                };

                await _repositoryFactory.GetRepository<AccountTransaction>().AddAsync(transaction);

                response.Success = true;
                response.Data = true;
                response.Messages.Add("Avance de efectivo procesado correctamente.");
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Messages.Add("Ocurrió un error al procesar el avance de efectivo.");
                response.Messages.Add(ex.Message);
            }

            return response;
        }

        public async Task<OperationResult<CreditCardPaymentConfirmationDto>> ValidateCreditCardPayment(PayCreditCardDto dto)
        {
            OperationResult<CreditCardPaymentConfirmationDto> response = new();

            try
            {
                #region Account Validation

                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.OriginAccountNumber));

                var card = await _repositoryFactory.GetRepository<CreditCard>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.CardNumber == dto.CreditCardNumber);

                if (account == null)
                {
                    response.Success = false;
                    response.Messages.Add("Esta cuenta no existe");
                    return response;
                }

                if (!account.IsActive)
                {
                    response.Success = false;
                    response.Messages.Add("Esta cuenta está inactiva");
                    return response;
                }

                if (card == null)
                {
                    response.Success = false;
                    response.Messages.Add("Esta tarjeta de Crédito no existe");
                    return response;
                }

                if (card.Status != CreditCardStatus.Active)
                {
                    response.Success = false;
                    response.Messages.Add("Esta tarjeta de Crédito está inactiva.");
                    return response;
                }


                #endregion

                #region Validate Debt

                if (card.CurrentDebit <= 0)
                {
                    response.Success = false;
                    response.Messages.Add("Esta tarjeta de crédito no tiene deudas pendientes.");
                    return response;
                }

                #endregion

                #region Balance Validation

                if (account.Balance < dto.Amount)
                {
                    response.Success = false;
                    response.Messages.Add("El importe excede el saldo disponible.");
                    return response;
                }

                #endregion

                #region Confirmation Data

                response.Success = true;

                // Customer Validation
                var customer = await _userService.GetByIdAsync(card.CustomerId);

                response.Data = new CreditCardPaymentConfirmationDto
                {
                    CardHolderName = customer == null ? "Usuario no encontrado" : (customer.FirstName + " " + customer.LastName),
                    CurrentDebt = card.CurrentDebit,
                    AmountToPay = dto.Amount
                };

                #endregion

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                response.Success = false;
                response.Messages.Add("Error inesperado");
            }

            return response;
        }

        public async Task<OperationResult<bool>> ConfirmCreditCardPayment(PayCreditCardDto dto)
        {
            OperationResult<bool> response = new();

            try
            {

                #region Model Validations

                var creditCardPaymentValidation = await ValidateCreditCardPayment(dto);

                if (!creditCardPaymentValidation.Success || creditCardPaymentValidation.Data == null)
                {

                    response.Success = creditCardPaymentValidation.Success;
                    response.Messages = creditCardPaymentValidation.Messages;
                    return response;
                }

                #endregion

                #region Get Models

                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.OriginAccountNumber));

                var card = await _repositoryFactory.GetRepository<CreditCard>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.CardNumber == dto.CreditCardNumber);

                #endregion

                #region Define amount to pay

                decimal amountToPay = dto.Amount;

                if (dto.Amount > card!.CurrentDebit)
                {
                    amountToPay = card.CurrentDebit;
                }

                #endregion

                #region Update balances

                account!.Balance -= amountToPay;
                card.CurrentDebit -= amountToPay;

                #endregion

                #region Save transaction

                AccountTransaction transaction = new()
                {
                    Amount = amountToPay,
                    MovementType = MovementType.Debit,
                    Origin = dto.OriginAccountNumber,
                    Beneficiary = dto.CreditCardNumber,
                    CreatedDate = DateTime.Now,
                    Status = TransactionStatus.Approved,
                    OperationType = OperationType.CreditCardPayment,
                    CreatedById = dto.TellerId
                };

                await SaveTransactionAsync(transaction);

                #endregion

                #region Save Changes

                await _repositoryFactory.GetRepository<SavingAccount>().UpdateAsync(account);
                await _repositoryFactory.GetRepository<CreditCard>().UpdateAsync(card);

                #endregion

                #region Send Email

                var customer = await _userService.GetByIdAsync(card.CustomerId);

                // LOGICA DE ENVIAR EMAIL

                #endregion

                response.Success = true;
                response.Data = true;
            }
            catch
            {
                response.Success = false;
                response.Messages.Add("Error inesperado");
            }

            return response;
        }

        #endregion

        #region LoanPayment

        public async Task<OperationResult<ConfirmLoanPaymentDto>> ValidateLoanPayment(PayLoanInstallmentDto dto)
        {
            OperationResult<ConfirmLoanPaymentDto> response = new();

            try
            {
               

                #region Account Validation

                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.OriginAccountNumber));

                var loan = await _repositoryFactory.GetRepository<Loan>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.LoanNumber == dto.loanNumber);

                if (account == null)
                {
                    response.Success = false;
                    response.Messages.Add("La cuenta no existe.");
                    return response;
                }

                if (!account.IsActive)
                {
                    response.Success = false;
                    response.Messages.Add("La cuenta no está activa.");
                    return response;
                }

                if (loan == null)
                {
                    response.Success = false;
                    response.Messages.Add("El préstamo no existe.");
                    return response;
                }

                if (loan.Status != LoanStatus.Active)
                {
                    response.Success = false;
                    response.Messages.Add("El préstamo no está activo.");
                    return response;
                }

                #endregion

                #region Balance Validation

                if (account.Balance < dto.amount)
                {
                    response.Success = false;
                    response.Messages.Add("El importe excede el saldo disponible.");
                    return response;
                }

                #endregion

                #region Confirmation Data

                var customerResponse = await _userService.GetByIdAsync(loan.CustomerId);

                response.Success = true;

                response.Data = new ConfirmLoanPaymentDto
                {
                    LoanHolderName = customerResponse.FirstName + " " + customerResponse.LastName,
                    AmountToPay = dto.amount
                };

                #endregion
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                response.Success = false;
                response.Messages.Add("Error inesperado");
            }

            return response;
        }

        public async Task<OperationResult<bool>> PayLoanAsync(PayLoanInstallmentDto dto)
        {
            OperationResult<bool> response = new();

            try
            {
                #region Model Validation

                var loanPaymentValidation = await ValidateLoanPayment(dto);

                if (!loanPaymentValidation.Success || loanPaymentValidation.Data == null)
                {
                    response.Success = loanPaymentValidation.Success;
                    response.Messages = loanPaymentValidation.Messages;
                    return response;
                }

                #endregion


                #region Get Models

                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.OriginAccountNumber));

                var loan = await _repositoryFactory.GetRepository<Loan>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.LoanNumber == dto.loanNumber);

                #endregion


                #region Get Pending Installments

                var installments = await _repositoryFactory.GetRepository<LoanInstallment>()
                    .Query()
                    .Where(x =>
                        x.LoanId == loan!.Id && !x.IsPaid)
                    .OrderBy(x => x.DueDate)
                    .ToListAsync();

                decimal remainingAmount = dto.amount;

                #endregion


                #region Apply Payment Sequentially

                foreach (var installment in installments)
                {
                    if (remainingAmount <= 0)
                        break;

                    decimal installmentAmount = installment.PaymentAmount;

                    if (remainingAmount >= installmentAmount)
                    {
                        // Full payment

                        remainingAmount -= installmentAmount;

                        installment.IsPaid = true;
                        installment.IsLate = false;
                        installment.CreatedDate = DateTime.Now;
                    }
                    else
                    {
                        // Partial payment
                        installment.PaymentAmount = installment.PaymentAmount - remainingAmount;

                        remainingAmount = 0;
                    }

                    await _repositoryFactory.GetRepository<LoanInstallment>().UpdateAsync(installment);
                }

                decimal appliedAmount = dto.amount - remainingAmount;

                var pendingInstallments = installments.Any(x => !x.IsPaid);

                if (!pendingInstallments)
                {
                    loan!.Status = LoanStatus.Completed;
                    await _repositoryFactory.GetRepository<Loan>().UpdateAsync(loan);
                }

                #endregion


                #region Debit Account

                account!.Balance -= appliedAmount;

                await _repositoryFactory.GetRepository<SavingAccount>().UpdateAsync(account);

                #endregion


                #region Register Transaction

                AccountTransaction transaction = new()
                {
                    OriginId = account.Id,
                    BankLoanId = loan?.Id ?? null,
                    Amount = appliedAmount,
                    MovementType = MovementType.Debit,
                    OperationType = OperationType.LoanPayment,
                    CreatedDate = DateTime.Now,
                    Status = TransactionStatus.Approved,
                    CreatedById = dto.TellerId
                };
                await SaveTransactionAsync(transaction);

                #endregion


                #region Send Email

                var customer = await _userService.GetByIdAsync(loan.CustomerId);

                // LOGICA DE ENVIAR EMAIL

                #endregion


                response.Success = true;
                response.Data = true;
                response.Messages.Add("El pago del préstamo se procesó correctamente.");

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                response.Success = false;
                response.Messages.Add("Se produjo un error al procesar el pago del préstamo.");

                return response;
            }
        }

        #endregion

        #region TransferToThird
        public async Task<OperationResult<ConfirmTransferToThirdPartyDto>> ValidateThirdPartyTransfer(TransferToThirdPartyDto dto)
        {
            OperationResult<ConfirmTransferToThirdPartyDto> response = new();

            try
            {

                #region Get Accounts

                var originAccount = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.OriginAccountNumber));


                var destinationAccount = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.DestinationAccountNumber));

                if (originAccount == null)
                {
                    response.Success = false;
                    response.Messages.Add("La cuenta de Origin no existe");
                    return response;
                }

                if (!originAccount.IsActive)
                {
                    response.Success = false;
                    response.Messages.Add("La cuenta de Origin no está activa");
                    return response;
                }

                if (destinationAccount == null)
                {
                    response.Success = false;
                    response.Messages.Add("La cuenta de destino no existe");
                    return response;
                }

                if (!destinationAccount.IsActive)
                {
                    response.Success = false;
                    response.Messages.Add("La cuenta de destino no está activa");
                    return response;
                }

                #endregion

                #region Amount Validation

                if (originAccount.Balance < dto.Amount)
                {
                    response.Success = false;
                    response.Messages.Add("El importe excede el saldo disponible.");
                    return response;
                }

                #endregion

                #region Get Customer

                var customerResponse = await _userService
                    .GetByIdAsync(destinationAccount.CustomerId);


                #endregion

                response.Success = true;

                response.Data = new ConfirmTransferToThirdPartyDto
                {
                    DestinationAccountHolder = $"{customerResponse.FirstName} {customerResponse.LastName}",

                    Amount = dto.Amount
                };

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                response.Success = false;
                response.Messages.Add("Error inesperado.");

                return response;
            }
        }

        public async Task<OperationResult<bool>> TransferToThirdPartyAsync(TransferToThirdPartyDto dto)
        {
            OperationResult<bool> response = new();

            try
            {
                #region Model Validations

                var validationResponse = await ValidateThirdPartyTransfer(dto);

                if (!validationResponse.Success || validationResponse.Data == null)
                {
                    response.Success = validationResponse.Success;
                    response.Messages = validationResponse.Messages;
                    return response;
                }

                #endregion

                #region Get Accounts

                var savingAccountRepo = _repositoryFactory.GetRepository<SavingAccount>();

                var originAccount = await savingAccountRepo
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.OriginAccountNumber));

                var destinationAccount = await savingAccountRepo
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.DestinationAccountNumber));

                if (originAccount == null || destinationAccount == null)
                {
                    response.Success = false;
                    response.Messages.Add("No fue posible encontrar las cuentas involucradas.");
                    return response;
                }

                #endregion

                #region Apply Transfer

                originAccount.Balance -= dto.Amount;
                destinationAccount.Balance += dto.Amount;

                await savingAccountRepo.UpdateAsync(originAccount);
                await savingAccountRepo.UpdateAsync(destinationAccount);

                #endregion

                #region Register Origin Transaction

                AccountTransaction debitTransaction = new()
                {
                    OriginId = originAccount.Id,
                    DestinationAccountId = destinationAccount.Id,
                    Amount = dto.Amount,
                    MovementType = MovementType.Debit,
                    OperationType = OperationType.BetweenAccounts,
                    Origin = dto.OriginAccountNumber,
                    Beneficiary = dto.DestinationAccountNumber,
                    CreatedDate = DateTime.Now,
                    Status = TransactionStatus.Approved,
                    CreatedById = dto.TellerId
                };

                await SaveTransactionAsync(debitTransaction);

                #endregion

                #region Register Destination Transaction

                AccountTransaction creditTransaction = new()
                {
                    OriginId = originAccount.Id,
                    DestinationAccountId = destinationAccount.Id,
                    Amount = dto.Amount,
                    MovementType = MovementType.Credit,
                    OperationType = OperationType.BetweenAccounts,
                    Origin = dto.OriginAccountNumber,
                    Beneficiary = dto.DestinationAccountNumber,
                    CreatedDate = DateTime.Now,
                    Status = TransactionStatus.Approved,
                    CreatedById = dto.TellerId
                };

                await SaveTransactionAsync(creditTransaction);
                #endregion

                response.Success = true;
                response.Data = true;
                response.Messages.Add("Transferencia completada con éxito.");

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                response.Success = false;
                response.Data = false;
                response.Messages.Add($"Error al procesar la transferencia: {ex.InnerException?.Message ?? ex.Message}");

                return response;
            }
        }

        #endregion

        // Teller funcitions end here
        #endregion

        private async Task SaveTransactionAsync(AccountTransaction transaction)
        {
            var _transactionRepository = _repositoryFactory.GetRepository<AccountTransaction>();

            try
            {
                await _transactionRepository.AddAsync(transaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                throw new Exception($"Error guardando transacción: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

    }
}
