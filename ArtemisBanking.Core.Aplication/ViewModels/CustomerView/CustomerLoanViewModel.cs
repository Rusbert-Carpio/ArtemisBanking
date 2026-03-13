namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerLoanViewModel
    {
        public int Id { get; set; }

        public string LoanNumber { get; set; } = string.Empty;

        public decimal Capital { get; set; }

        public decimal MonthlyPayment { get; set; }

        public int TermInMonths { get; set; }

        public decimal InterestRate { get; set; }

        public decimal TotalAmountToPay { get; set; }

        public string Status { get; set; } = string.Empty;

        public int TotalInstallments { get; set; }

        public int PaidInstallments { get; set; }

        public decimal PendingAmount { get; set; }

        public bool IsOverdue { get; set; }
    }
}