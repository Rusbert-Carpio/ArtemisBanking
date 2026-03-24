namespace ArtemisBanking.Core.Aplication.Dtos.Dashboard
{
    public class DashboardDto
    {
        // Usuarios
        public int TotalClients { get; set; }
        public int TotalTellers { get; set; }
        public int TotalAdmins { get; set; }
        public int ActiveClients { get; set; }
        public int InactiveClients { get; set; }

        // Cuentas de ahorro
        public int TotalSavingsAccounts { get; set; }
        public int ActiveSavingsAccounts { get; set; }
        public decimal TotalSavingsBalance { get; set; }

        // Préstamos
        public int TotalActiveLoans { get; set; }
        public int TotalCompletedLoans { get; set; }
        public decimal TotalLoanCapital { get; set; }
        public decimal AverageClientDebt { get; set; }

        // Tarjetas de crédito
        public int TotalActiveCreditCards { get; set; }
        public int TotalCancelledCreditCards { get; set; }
        public decimal TotalCreditDebt { get; set; }

        // Transacciones
        public int TotalTransactions { get; set; }
        public int TodayTransactions { get; set; }

        // Pagos
        public int TotalPayments { get; set; }
        public int TodayPayments { get; set; }

        // Totales productos financieros 
        public int TotalFinancialProducts { get; set; }
    }
}