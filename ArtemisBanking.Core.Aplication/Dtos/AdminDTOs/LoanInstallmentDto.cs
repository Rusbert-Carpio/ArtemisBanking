namespace ArtemisBanking.Core.Aplication.Dtos.Loan
{
    public class LoanInstallmentDto
    {
        public int Id { get; set; }
        public int LoanId { get; set; }
        public int InstallmentNumber { get; set; }
        public DateTime DueDate { get; set; }
        public decimal PaymentAmount { get; set; }
        public decimal PrincipalPaid { get; set; }
        public decimal InterestPaid { get; set; }
        public decimal BalanceAfter { get; set; }
        public bool IsPaid { get; set; }
        public bool IsLate { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}