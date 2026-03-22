using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CashTransaction;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.Loan;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.TransferToThird;
using ArtemisBanking.Core.Aplication.Dtos.Email;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class AccountTransactionService : IAccountTransactionService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IApplicationUserService _userService;
        private readonly IEmailService _emailService;
        public AccountTransactionService(IRepositoryFactory repositoryFactory,
            IApplicationUserService userService,
            IEmailService emailService)
        {
            _repositoryFactory = repositoryFactory;
            _userService = userService;
            _emailService = emailService;
        }

        public async Task<ConfirmTransactionDto> ValidateDeposit(CashTransactionDto dto)
        {
            try
            {
                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.AccountNumber));

                if (account == null)
                {
                    throw new Exception("Cuenta de origen no existe");
                }

                if (!account.IsActive)
                {
                    throw new Exception("Cuenta de origen esta inactiva");
                }

                if (dto.Amount == 0)
                {
                    throw new Exception("Monto ingresado es invalido");
                }

                var customer = await _userService.GetByIdAsync(account.CustomerId);

                if (customer == null)
                {
                    throw new Exception("Cliente no encontrado");
                }

                return new ConfirmTransactionDto
                {
                    Amount = dto.Amount,
                    CustomerName = (customer.FirstName + " " + customer.LastName)
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al validar el depósito: {ex.Message}", ex);
            }
        }

        public async Task<bool> ConfirmDeposit(CashTransactionDto dto)
        {
            try
            {

                var loggedUser = await _userService.GetLoggedUserAsync();

                var depositValidations = await ValidateDeposit(dto);

                var _transactionRepository = _repositoryFactory.GetRepository<AccountTransaction>();
                var _accountRepository = _repositoryFactory.GetRepository<SavingAccount>();

                var account = await _accountRepository
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.AccountNumber));

                if (account == null)
                {
                    throw new Exception("El número de cuenta no es válido");
                }

                account.Balance += dto.Amount;

                await _accountRepository.UpdateAsync(account);

                var transaction = new AccountTransaction
                {
                    OperationType = OperationType.Deposit,
                    Amount = dto.Amount,
                    MovementType = MovementType.Credit,
                    Origin = "Deposito",
                    CreatedDate = DateTime.Now,
                    Beneficiary = dto.AccountNumber,
                    CreatedById = loggedUser.Id ?? "",
                    Status = TransactionStatus.Approved,
                    DestinationAccountId = account.Id
                };

                await SaveTransactionAsync(transaction);
                var customer = await _userService.GetByIdAsync(account.CustomerId ?? "");
                var lastFourDigits = dto.AccountNumber[^4..];

                await _emailService.SendAsync(new EmailRequestDto
                {
                    To = customer.Email,
                    Subject = $"Depósito realizado a su cuenta {lastFourDigits}",
                    BodyLines =
                    [
                        $"Estimado/a <strong>{customer.FirstName} {customer.LastName}</strong>,",
                        $"Le informamos que se ha realizado un <strong>depósito</strong> a su cuenta.",
                        $"<strong>Monto depositado:</strong> {dto.Amount:C2}",
                        $"<strong>Cuenta destino:</strong> {lastFourDigits}",
                        "Si usted no reconoce esta operación, comuníquese con nosotros de inmediato."
                    ]
                });

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al confirmar el depósito: {ex.Message}", ex);
            }
        }

        public async Task<ConfirmTransactionDto> ValidateWithdraw(CashTransactionDto dto)
        {
            try
            {
                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.AccountNumber));

                if (account == null)
                {
                    throw new Exception("El número de cuenta no es válido o la cuenta no existe");
                }

                if (!account.IsActive)
                {
                    throw new Exception("La cuenta está inactiva.");
                }

                if (account.Balance < dto.Amount)
                {
                    throw new Exception("El monto excede el saldo de la cuenta.");
                }

                if (dto.Amount == 0)
                {
                    throw new Exception("El monto no es válido");
                }

                var customer = await _userService.GetByIdAsync(account.CustomerId);

                if (customer == null)
                {
                    throw new Exception("Cliente no encontrado");
                }

                var model = new ConfirmTransactionDto
                {
                    Amount = dto.Amount,
                    CustomerName = (customer.FirstName + " " + customer.LastName)
                };

                return model;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inesperado al validar el retiro: {ex.Message}", ex);
            }
        }

        public async Task<bool> ConfirmWithdraw(CashTransactionDto dto)
        {
            try
            {

                var loggedUser = await _userService.GetLoggedUserAsync();

                var withDrawValidation = await ValidateWithdraw(dto);

                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                     .Query()
                     .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.AccountNumber));

                if (account == null)
                    throw new Exception("Cuenta no encontrada");

                account.Balance -= dto.Amount;

                await _repositoryFactory.GetRepository<SavingAccount>().UpdateAsync(account);

                var transaction = new AccountTransaction
                {
                    Status = TransactionStatus.Approved,
                    Amount = dto.Amount,
                    CreatedDate = DateTime.Now,
                    MovementType = MovementType.Debit,
                    OperationType = OperationType.Withdrawal,
                    Origin = dto.AccountNumber,
                    Beneficiary = "Retiro",
                    CreatedById = loggedUser.Id ?? ""
                };

                await SaveTransactionAsync(transaction);

                var customer = await _userService.GetByIdAsync(account.CustomerId ?? "");
                var lastFourDigits = dto.AccountNumber[^4..];

                await _emailService.SendAsync(new EmailRequestDto
                {
                    To = customer.Email,
                    Subject = $"Retiro realizado a su cuenta {lastFourDigits}",
                    BodyLines =
                    [
                        $"Estimado/a <strong>{customer.FirstName} {customer.LastName}</strong>,",
                        $"Le informamos que se ha realizado un <strong>retiro</strong> de su cuenta.",
                        $"<strong>Monto retirado:</strong> {dto.Amount:C2}",
                        $"<strong>Cuenta origen:</strong> {lastFourDigits}",
                        "Si usted no reconoce esta operación, comuníquese con nosotros de inmediato."
                    ]
                });

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al confirmar el retiro: {ex.Message}", ex);
            }
        }

        public async Task<CreditCardPaymentConfirmationDto> ValidateCreditCardPayment(PayCreditCardDto dto)
        {
            try
            {
                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.OriginAccountNumber));

                var card = await _repositoryFactory.GetRepository<CreditCard>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.CardNumber == dto.CreditCardNumber);

                if (account == null)
                {
                    throw new Exception("Esta cuenta no existe");
                }

                if (!account.IsActive)
                {
                    throw new Exception("Esta cuenta está inactiva");
                }

                if (card == null)
                {
                    throw new Exception("Esta tarjeta de Crédito no existe");
                }

                if (card.Status != CreditCardStatus.Active)
                {
                    throw new Exception("Esta tarjeta de Crédito está inactiva.");
                }

                if (card.CurrentDebit <= 0)
                {
                    throw new Exception("Esta tarjeta de crédito no tiene deudas pendientes.");
                }

                if (account.Balance < dto.Amount)
                {
                    throw new Exception("El importe excede el saldo disponible.");
                }

                var customer = await _userService.GetByIdAsync(card.CustomerId);

                return new CreditCardPaymentConfirmationDto
                {
                    CardHolderName = customer == null
                        ? "Usuario no encontrado"
                        : (customer.FirstName + " " + customer.LastName),
                    CurrentDebt = card.CurrentDebit,
                    AmountToPay = dto.Amount
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al validar el pago de tarjeta de crédito: {ex.Message}", ex);
            }
        }

        public async Task<bool> ConfirmCreditCardPayment(PayCreditCardDto dto)
        {
            try
            {
                var loggedUser = await _userService.GetLoggedUserAsync();

                var validationResult = await ValidateCreditCardPayment(dto);

                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.OriginAccountNumber));

                if (account == null)
                    throw new Exception("Cuenta de origen no encontrada");

                var card = await _repositoryFactory.GetRepository<CreditCard>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.CardNumber == dto.CreditCardNumber);

                if (card == null)
                    throw new Exception("Tarjeta de crédito no encontrada");

                decimal amountToPay = dto.Amount;

                if (dto.Amount > card.CurrentDebit)
                {
                    amountToPay = card.CurrentDebit;
                }

                account.Balance -= amountToPay;
                card.CurrentDebit -= amountToPay;

                AccountTransaction transaction = new()
                {
                    Amount = amountToPay,
                    MovementType = MovementType.Debit,
                    Origin = dto.OriginAccountNumber,
                    Beneficiary = dto.CreditCardNumber,
                    CreatedDate = DateTime.Now,
                    Status = TransactionStatus.Approved,
                    OperationType = OperationType.CreditCardPayment,
                    CreatedById = loggedUser.Id ?? "",
                    OriginId = account.Id,
                    CreditCardId = card.Id
                };

                await SaveTransactionAsync(transaction);

                await _repositoryFactory.GetRepository<SavingAccount>().UpdateAsync(account);
                await _repositoryFactory.GetRepository<CreditCard>().UpdateAsync(card);

                var customer = await _userService.GetByIdAsync(card.CustomerId ?? "");
                var lastFourDigitsCard = dto.CreditCardNumber[^4..];
                var lastFourDigitsAccount = dto.OriginAccountNumber[^4..];

                await _emailService.SendAsync(new EmailRequestDto
                {
                    To = customer.Email,
                    Subject = $"Pago realizado a la tarjeta {lastFourDigitsCard}",
                    BodyLines =
                    [
                        $"Estimado/a <strong>{customer.FirstName} {customer.LastName}</strong>,",
                        $"Le informamos que se ha realizado un <strong>pago a su tarjeta de crédito</strong>.",
                        $"<strong>Monto pagado:</strong> {amountToPay:C2}",
                        $"<strong>Cuenta origen:</strong> {lastFourDigitsAccount}",
                        $"<strong>Tarjeta destino:</strong> {lastFourDigitsCard}",
                        "Si usted no reconoce esta operación, comuníquese con nosotros de inmediato."
                    ]
                });

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al confirmar el pago de tarjeta de crédito: {ex.Message}", ex);
            }
        }

        public async Task<ConfirmLoanPaymentDto> ValidateLoanPayment(PayLoanInstallmentDto dto)
        {
            try
            {
                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.OriginAccountNumber));

                var loan = await _repositoryFactory.GetRepository<Loan>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.LoanNumber == dto.loanNumber);

                if (account == null)
                {
                    throw new Exception("La cuenta no existe.");
                }

                if (!account.IsActive)
                {
                    throw new Exception("La cuenta no está activa.");
                }

                if (loan == null)
                {
                    throw new Exception("El préstamo no existe.");
                }

                if (loan.Status != LoanStatus.Active)
                {
                    throw new Exception("El préstamo no está activo.");
                }

                if (account.Balance < dto.amount)
                {
                    throw new Exception("El importe excede el saldo disponible.");
                }

                var customerResponse = await _userService.GetByIdAsync(loan.CustomerId);

                return new ConfirmLoanPaymentDto
                {
                    LoanHolderName = customerResponse.FirstName + " " + customerResponse.LastName,
                    AmountToPay = dto.amount
                };

            }
            catch (Exception ex)
            {
                throw new Exception($"Error al validar el pago del préstamo: {ex.Message}", ex);
            }
        }

        public async Task<bool> PayLoanAsync(PayLoanInstallmentDto dto)
        {
            try
            {
                var loggedUser = await _userService.GetLoggedUserAsync();

                var loanPaymentValidation = await ValidateLoanPayment(dto);

                var account = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.OriginAccountNumber));

                var loan = await _repositoryFactory.GetRepository<Loan>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.LoanNumber == dto.loanNumber);

                if (account == null)
                    throw new Exception("La cuenta no existe.");

                if (loan == null)
                    throw new Exception("El préstamo no existe.");


                var installments = await _repositoryFactory.GetRepository<LoanInstallment>()
                    .Query()
                    .Where(x =>
                        x.LoanId == loan.Id && x.IsPaid)
                    .OrderBy(x => x.DueDate)
                    .ToListAsync();

                decimal remainingAmount = dto.amount;

                foreach (var installment in installments)
                {
                    if (remainingAmount <= 0)
                        break;

                    decimal installmentAmount = installment.PaymentAmount;

                    if (remainingAmount >= installmentAmount)
                    {
                        remainingAmount -= installmentAmount;

                        installment.IsPaid = true;
                        installment.IsLate = false;
                        installment.CreatedDate = DateTime.Now;
                    }
                    else
                    {
                        installment.PaymentAmount = installment.PaymentAmount - remainingAmount;

                        remainingAmount = 0;
                    }

                    await _repositoryFactory.GetRepository<LoanInstallment>().UpdateAsync(installment);
                }

                decimal appliedAmount = dto.amount - remainingAmount;

                var pendingInstallments = installments.Any(x => !x.IsPaid);

                if (!pendingInstallments)
                {
                    loan.Status = LoanStatus.Completed;
                    await _repositoryFactory.GetRepository<Loan>().UpdateAsync(loan);
                }

                account.Balance -= appliedAmount;

                await _repositoryFactory.GetRepository<SavingAccount>().UpdateAsync(account);

                AccountTransaction transaction = new()
                {
                    OriginId = account.Id,
                    BankLoanId = loan?.Id ?? null,
                    Amount = appliedAmount,
                    MovementType = MovementType.Debit,
                    OperationType = OperationType.LoanPayment,
                    CreatedDate = DateTime.Now,
                    Status = TransactionStatus.Approved,
                    CreatedById = loggedUser.Id ?? "",
                    Origin = account.AccountId.ToString(),
                    Beneficiary = loan?.LoanNumber ?? ""
                };

                await SaveTransactionAsync(transaction);

                var customer = await _userService.GetByIdAsync(loan.CustomerId ?? "");
                var lastFourDigits = dto.OriginAccountNumber[^4..];

                await _emailService.SendAsync(new EmailRequestDto
                {
                    To = customer.Email,
                    Subject = $"Pago realizado al préstamo {loan.LoanNumber}",
                    BodyLines =
                    [
                        $"Estimado/a <strong>{customer.FirstName} {customer.LastName}</strong>,",
                        $"Le informamos que se ha realizado un <strong>pago a su préstamo</strong>.",
                        $"<strong>Monto pagado:</strong> {appliedAmount:C2}",
                        $"<strong>Cuenta origen:</strong> {lastFourDigits}",
                        $"<strong>Número de préstamo:</strong> {loan.LoanNumber}",
                        "Si usted no reconoce esta operación, comuníquese con nosotros de inmediato."
                    ]
                });

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Se produjo un error al procesar el pago del préstamo: {ex.Message}", ex);
            }
        }

        public async Task<ConfirmTransferToThirdPartyDto> ValidateThirdPartyTransfer(TransferToThirdPartyDto dto)
        {
            try
            {
                var originAccount = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.OriginAccountNumber));

                var destinationAccount = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.DestinationAccountNumber));

                if (originAccount == null)
                {
                    throw new Exception("La cuenta de Origin no existe");
                }

                if (!originAccount.IsActive)
                {
                    throw new Exception("La cuenta de Origin no está activa");
                }

                if (destinationAccount == null)
                {
                    throw new Exception("La cuenta de destino no existe");
                }

                if (!destinationAccount.IsActive)
                {
                    throw new Exception("La cuenta de destino no está activa");
                }

                if (originAccount.Balance < dto.Amount)
                {
                    throw new Exception("El importe excede el saldo disponible.");
                }

                var customerResponse = await _userService
                    .GetByIdAsync(destinationAccount.CustomerId);

                return new ConfirmTransferToThirdPartyDto
                {
                    DestinationAccountHolder = $"{customerResponse.FirstName} {customerResponse.LastName}",
                    Amount = dto.Amount
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al validar la transferencia: {ex.Message}", ex);
            }
        }

        public async Task<bool> TransferToThirdPartyAsync(TransferToThirdPartyDto dto)
        {
            try
            {
                var loggedUser = await _userService.GetLoggedUserAsync();

                var validationResponse = await ValidateThirdPartyTransfer(dto);

                var originAccount = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.OriginAccountNumber));

                var destinationAccount = await _repositoryFactory.GetRepository<SavingAccount>()
                    .Query()
                    .FirstOrDefaultAsync(ac => ac.AccountId == int.Parse(dto.DestinationAccountNumber));

                if (originAccount == null)
                    throw new Exception("La cuenta de origen no existe");

                if (destinationAccount == null)
                    throw new Exception("La cuenta de destino no existe");

                originAccount.Balance -= dto.Amount;
                destinationAccount.Balance += dto.Amount;

                await _repositoryFactory.GetRepository<SavingAccount>().UpdateAsync(originAccount);
                await _repositoryFactory.GetRepository<SavingAccount>().UpdateAsync(destinationAccount);

                AccountTransaction debitTransaction = new()
                {
                    OriginId = originAccount.Id,
                    DestinationAccountId = destinationAccount.Id,
                    Amount = dto.Amount,
                    MovementType = MovementType.Debit,
                    OperationType = OperationType.BetweenAccounts,
                    CreatedDate = DateTime.Now,
                    Status = TransactionStatus.Approved,
                    CreatedById = loggedUser.Id ?? "",
                    Origin = originAccount.AccountId.ToString(),
                    Beneficiary = destinationAccount.AccountId.ToString(),
                };

                await SaveTransactionAsync(debitTransaction);

                AccountTransaction creditTransaction = new()
                {
                    OriginId = originAccount.Id,
                    DestinationAccountId = destinationAccount.Id,
                    Amount = dto.Amount,
                    MovementType = MovementType.Credit,
                    OperationType = OperationType.BetweenAccounts,
                    CreatedDate = DateTime.Now,
                    Status = TransactionStatus.Approved,
                    CreatedById = loggedUser.Id ?? "",
                    Origin = originAccount.AccountId.ToString(),
                    Beneficiary = destinationAccount.AccountId.ToString(),
                };

                await SaveTransactionAsync(creditTransaction);

                var lastFourDigitsOrigin = dto.OriginAccountNumber[^4..];
                var lastFourDigitsDestination = dto.DestinationAccountNumber[^4..];

                var sender = await _userService.GetByIdAsync(originAccount.CustomerId ?? "");

                await _emailService.SendAsync(new EmailRequestDto
                {
                    To = sender.Email,
                    Subject = $"Transacción realizada a la cuenta {lastFourDigitsDestination}",
                    BodyLines =
                    [
                        $"Estimado/a <strong>{sender.FirstName} {sender.LastName}</strong>,",
                        $"Le informamos que ha realizado una <strong>transferencia</strong> a otra cuenta exitosamente.",
                        $"<strong>Monto transferido:</strong> {dto.Amount:C2}",
                        $"<strong>Cuenta destino:</strong> {lastFourDigitsDestination}",
                        "Si usted no reconoce esta operación, comuníquese con nosotros de inmediato."
                    ]
                });

                var receiver = await _userService.GetByIdAsync(destinationAccount.CustomerId ?? "");

                await _emailService.SendAsync(new EmailRequestDto
                {
                    To = receiver.Email,
                    Subject = $"Transacción enviada desde la cuenta {lastFourDigitsOrigin}",
                    BodyLines =
                    [
                        $"Estimado/a <strong>{receiver.FirstName} {receiver.LastName}</strong>,",
                        $"Le informamos que ha <strong>recibido una transferencia</strong> en su cuenta.",
                        $"<strong>Monto recibido:</strong> {dto.Amount:C2}",
                        $"<strong>Cuenta origen:</strong> {lastFourDigitsOrigin}",
                        "Si usted no reconoce esta operación, comuníquese con nosotros de inmediato."
                    ]
                });

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al procesar la transferencia: {ex.Message}", ex);
            }
        }

        private async Task SaveTransactionAsync(AccountTransaction transaction)
        {
            var _transactionRepository = _repositoryFactory.GetRepository<AccountTransaction>();
            try
            {
                await _transactionRepository.AddAsync(transaction);
            }
            catch (Exception)
            {
                 throw;                                     
            }
        }
    }
}
