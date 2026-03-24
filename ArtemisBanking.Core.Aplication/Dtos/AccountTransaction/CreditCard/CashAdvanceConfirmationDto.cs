namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard
{
    public class CashAdvanceConfirmationDto
    {
        public required string CardHolderName { get; set; }
        public required string DestinationAccountNumber { get; set; }
        public decimal AvailableCredit { get; set; }
        public decimal AmountToAdvance { get; set; }
        public decimal InterestRateApplied { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal TotalChargedToCard { get; set; }
    }
}