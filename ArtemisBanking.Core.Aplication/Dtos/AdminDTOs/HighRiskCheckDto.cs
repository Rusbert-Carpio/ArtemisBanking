
namespace ArtemisBanking.Core.Aplication.Dtos.Loan
{
    public class HighRiskCheckDto
    {
        public decimal ClientCurrentDebt { get; set; }
        public decimal NewLoanTotal { get; set; }
        public decimal SystemAverageDebt { get; set; }
        public bool IsHighRiskByCurrentDebt { get; set; }
        public bool IsHighRiskAfterLoan { get; set; }
    }
}
