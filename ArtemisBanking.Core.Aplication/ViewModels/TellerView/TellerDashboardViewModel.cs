namespace ArtemisBanking.Core.Aplication.ViewModels.TellerView
{
    public class TellerDashboardViewModel
    {
        public int TotalTransactionsToday { get; set; }
        public int LoanPaymentsAmountToday { get; set; }
        public int CreditCardPaymentsAmountToday { get; set; }
        public int TotalPaymentsAmountToday { get; set; }
        public int DepositsAmountToday { get; set; }
        public int WithdrawalsAmountToday { get; set; }
    }
}
