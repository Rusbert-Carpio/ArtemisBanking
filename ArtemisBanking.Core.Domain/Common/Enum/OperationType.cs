namespace ArtemisBanking.Core.Domain.Common.Enum
{
    public enum OperationType
    {
        ExpressTransaction = 1,
        BeneficiaryTransaction,
        CreditCardPayment,
        LoanPayment,
        Consumption,
        Deposit,
        Withdrawal,
        BetweenAccounts,
        CashAdvance,
        TransferToThird
    }
}