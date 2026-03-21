namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.Loan
{
    public class ConfirmLoanPaymentDto
    {
        public string? LoanHolderName { get; set; }
        public decimal AmountToPay { get; set; }
    }
}
