using ArtemisBanking.Core.Domain.SharedInterfaces;

namespace ArtemisBanking.Core.Domain.Entities
{
    /// <summary>
    /// Representa a un beneficiario asociado a un cliente, incluidos los detalles de su cuenta y la marca 
    /// de tiempo de creación.
    /// </summary>
    /// <remarks>Esta clase sirve como modelo de datos para gestionar la información del beneficiario 
    /// dentro de la aplicación. Incluye propiedades para rastrear la identidad del beneficiario, el 
    /// cliente asociado y los detalles de la cuenta. La propiedad "BeneficiaryAccount" proporciona 
    /// una referencia a la cuenta de ahorros relacionada, que puede ser nula si no se configura.</remarks>
    public class Beneficiary : IDefaultEntity
    {
        // PK
        public required int Id { get; set; }

        // FK
        public required string CustomerId { get; set; }         // FK to AppUser (Role: Customer) 
        public required int BeneficiaryAccountId { get; set; }

        // Properties
        public required DateTime CreatedAt { get; set; }

        // Inherited
        public bool IsDeleted { get; set; }
        public string CreatedById { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }

        // Navigation Properties
        public SavingAccount? BeneficiaryAccount { get; set; }
    }
}