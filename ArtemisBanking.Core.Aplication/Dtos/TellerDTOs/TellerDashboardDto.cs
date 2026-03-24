namespace ArtemisBanking.Core.Aplication.Dtos.TellerDTOs
{
    public class TellerDashboardDto
    {
        public int TotalTransactionsToday { get; set; }
        public int LoanPaymentsAmountToday { get; set; }
        public int CreditCardPaymentsAmountToday { get; set; }
        public int TotalPaymentsAmountToday { get; set; }
        public int DepositsAmountToday { get; set; }
        public int WithdrawalsAmountToday { get; set; }
    }
}
