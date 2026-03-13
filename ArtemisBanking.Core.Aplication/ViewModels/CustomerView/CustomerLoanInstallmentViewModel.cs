namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerLoanInstallmentViewModel
    {
        public DateTime DueDate { get; set; }

        public decimal PaymentAmount { get; set; }

        public decimal PrincipalPaid { get; set; }

        public decimal InterestPaid { get; set; }

        public decimal BalanceAfter { get; set; }

        public bool IsLate { get; set; }

        public bool IsPaid { get; set; }
    }
}