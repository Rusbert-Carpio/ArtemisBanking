namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard
{
    public class CashAdvanceConfirmationDto
    {
        public string CardHolderName { get; set; } = string.Empty;
        public string DestinationAccountNumber { get; set; } = string.Empty;
        public decimal AvailableCredit { get; set; }
        public decimal AmountToAdvance { get; set; }
    }
}