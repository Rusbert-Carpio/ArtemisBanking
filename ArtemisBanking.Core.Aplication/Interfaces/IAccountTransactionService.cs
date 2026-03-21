using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CashTransaction;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.Loan;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.TransferToThird;

namespace ArtemisBanking.Core.Aplication.Interfaces
{
    public interface IAccountTransactionService
    {
        Task<bool> ConfirmCreditCardPayment(PayCreditCardDto dto);
        Task<bool> ConfirmDeposit(CashTransactionDto dto);
        Task<bool> ConfirmWithdraw(CashTransactionDto dto);
        Task<bool> PayLoanAsync(PayLoanInstallmentDto dto);
        Task<bool> TransferToThirdPartyAsync(TransferToThirdPartyDto dto);
        Task<CreditCardPaymentConfirmationDto> ValidateCreditCardPayment(PayCreditCardDto dto);
        Task<ConfirmTransactionDto> ValidateDeposit(CashTransactionDto dto);
        Task<ConfirmLoanPaymentDto> ValidateLoanPayment(PayLoanInstallmentDto dto);
        Task<ConfirmTransferToThirdPartyDto> ValidateThirdPartyTransfer(TransferToThirdPartyDto dto);
        Task<ConfirmTransactionDto> ValidateWithdraw(CashTransactionDto dto);
    }
}