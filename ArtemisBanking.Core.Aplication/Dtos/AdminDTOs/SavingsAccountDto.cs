namespace ArtemisBanking.Core.Aplication.Dtos.SavingsAccount
{
    public class SavingsAccountDto
    {
        public int Id { get; set; }
        public required string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public required string AccountType { get; set; }
        public required string Status { get; set; }
        public required string CustomerId { get; set; }
        public string? CustomerFullName { get; set; }
        public required string CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool HasError { get; set; }
        public List<string> Errors { get; set; }
    }
}