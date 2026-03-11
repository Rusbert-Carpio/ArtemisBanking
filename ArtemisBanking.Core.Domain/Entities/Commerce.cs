using ArtemisBanking.Core.Domain.SharedInterfaces;

namespace ArtemisBanking.Core.Domain.Entities
{
    /// Representa un comercio afiliado al sistema Hermes Pay para procesamiento
    /// de pagos con tarjeta de crédito a través de la Web API.
    public class Commerce : IDefaultEntity
    {
        // PK
        public int Id { get; set; }
        // Properties
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required string Logo { get; set; } 
        public required bool IsActive { get; set; }
        // Inherited
        public bool IsDeleted { get; set; }
        public required string CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }
        // Navigation Properties
        public ICollection<CreditCardTransaction>? Transactions { get; set; }
    }
}