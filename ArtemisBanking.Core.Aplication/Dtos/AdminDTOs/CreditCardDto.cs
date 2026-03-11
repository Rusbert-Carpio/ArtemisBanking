namespace ArtemisBanking.Core.Aplication.Dtos.CreditCard
{
    public class CreditCardDto
    {
        public int Id { get; set; }
        public required string CardNumber { get; set; }
        public string? LastFourDigits => CardNumber.Length >= 4
            ? CardNumber[^4..] : CardNumber;
        public required string CustomerId { get; set; }
        public string? CustomerFullName { get; set; }
        public required string AdminId { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal CurrentDebit { get; set; }
        public decimal AvailableBalance => CreditLimit - CurrentDebit;
        public required string ExpirationDate { get; set; }
        public required string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool HasError { get; set; }
        public List<string> Errors { get; set; } = [];
    }
}