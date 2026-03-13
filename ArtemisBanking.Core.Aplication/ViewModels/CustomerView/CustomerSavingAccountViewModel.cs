namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerSavingAccountViewModel
    {
        public int Id { get; set; }

        public int AccountId { get; set; }

        public decimal Balance { get; set; }

        public string AccountType { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}