namespace ArtemisBanking.Core.Aplication.Dtos.Loan
{
    public class LoanDto
    {
        public int Id { get; set; }
        public required string LoanNumber { get; set; }
        public required string CustomerId { get; set; }
        public string? CustomerFullName { get; set; }
        public string? CustomerIdentification { get; set; }
        public required string AdminId { get; set; }
        public decimal Capital { get; set; }
        public decimal MonthlyPayment { get; set; }
        public int TermInMonths { get; set; }
        public decimal InterestRate { get; set; }
        public decimal TotalAmountToPay { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal PendingAmount { get; set; }
        public required string Status { get; set; }
        public bool IsHighRisk { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool HasError { get; set; }
        public List<string> Errors { get; set; }
    }
}