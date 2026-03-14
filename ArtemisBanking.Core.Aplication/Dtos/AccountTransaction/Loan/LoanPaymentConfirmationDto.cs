namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.Loan
{
    public class LoanPaymentConfirmationDto
    {
        public string? LoanHolderName { get; set; } 
        public decimal AmountToPay { get; set; }
    }
}
