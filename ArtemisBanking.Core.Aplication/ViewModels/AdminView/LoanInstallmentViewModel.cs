namespace ArtemisBanking.Core.Aplication.ViewModels
{
    public class LoanInstallmentViewModel
    {
        public int Id { get; set; }
        public int LoanId { get; set; }
        public string? LoanNumber { get; set; }
        public string? CustomerFullName { get; set; }
        public int InstallmentNumber { get; set; }
        public DateTime DueDate { get; set; }
        public decimal PaymentAmount { get; set; }
        public decimal PrincipalPaid { get; set; }
        public decimal InterestPaid { get; set; }
        public decimal BalanceAfter { get; set; }
        public bool IsPaid { get; set; }
        public bool IsLate { get; set; }
        public DateTime? PaidDate { get; set; }
    }
}