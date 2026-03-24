using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CashTransaction;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.Loan;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.TransferToThird;

namespace ArtemisBanking.Core.Aplication.Interfaces
{
    public interface IAccountTransactionCustomerService
    {
        Task<OperationResult<bool>> ConfirmCreditCardPayment(PayCreditCardDto dto);
        Task<OperationResult<bool>> Deposit(CashTransactionDto dto);
        Task<OperationResult<bool>> PayLoanAsync(PayLoanInstallmentDto dto);
        Task<OperationResult<bool>> TransferToThirdPartyAsync(TransferToThirdPartyDto dto);
        Task<OperationResult<bool>> ProcessCashAdvanceAsync(CashAdvanceDto dto);

        Task<OperationResult<CreditCardPaymentConfirmationDto>> ValidateCreditCardPayment(PayCreditCardDto dto);
        Task<OperationResult<ConfirmTransactionDto>> ValidateDeposit(CashTransactionDto dto);
        Task<OperationResult<ConfirmLoanPaymentDto>> ValidateLoanPayment(PayLoanInstallmentDto dto);
        Task<OperationResult<ConfirmTransferToThirdPartyDto>> ValidateThirdPartyTransfer(TransferToThirdPartyDto dto);
        Task<OperationResult<ConfirmTransactionDto>> ValidateWithdraw(CashTransactionDto dto);
        Task<OperationResult<CashAdvanceConfirmationDto>> ValidateCashAdvanceAsync(CashAdvanceDto dto);

        Task<OperationResult<bool>> Withdraw(CashTransactionDto dto);
    }
}