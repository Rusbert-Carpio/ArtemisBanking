namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerBeneficiaryViewModel
    {
        public int Id { get; set; }
        public int BeneficiaryAccountId { get; set; }
        public int AccountNumber { get; set; }
        public string? BeneficiaryFullName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}