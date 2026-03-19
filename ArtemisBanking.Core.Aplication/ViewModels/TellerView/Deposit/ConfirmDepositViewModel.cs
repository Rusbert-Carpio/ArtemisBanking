namespace ArtemisBanking.Core.Aplication.ViewModels.TellerView.Deposit
{
    public class ConfirmDepositViewModel
    {
        public string? AccountNumber { get; set; } 
        public decimal Amount { get; set; }
        public string? TellerId { get; set; } 
        public string? CustomerName { get; set; }
    }
}
