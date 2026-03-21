using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtemisBanking.Core.Domain.Entities
{
    /// <summary>
    /// Representa una cuenta de ahorros, incluyendo la identificación, el saldo, el estado y las 
    /// entidades relacionadas para la gestión de los detalles y las transacciones de la cuenta.
    /// </summary>
    /// <remarks>La clase SavingAccount proporciona propiedades para vincular a usuarios clientes 
    /// y administradores, realizar el seguimiento de la creación de cuentas y especificar el tipo 
    /// de cuenta. También permite la navegación a los beneficiarios asociados y las transacciones, 
    /// lo que permite una gestión integral de las cuentas y la integración con las operaciones bancarias.</remarks>
    public class SavingAccount : IDefaultEntity
    {
        // PK
        public int Id { get; set; }

        // FK
        public int AccountId { get; set; }
        public string? CustomerId { get; set; }                    // FK to AppUser (Role: Customer)
        public string? AdminId { get; set; }                       // FK to AppUser (Role: Admin)

        // Properties
        public decimal Balance { get; set; }
        public  bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public SavingsAccountType? AccountType { get; set; }     // Primary or Secundary
        public SavingsAccountStatus? Status { get; set; }
        public decimal? BalanceAtCancellation { get; set; }
        public DateTime? CancelledAt { get; set; }

        // Inherited
        public bool IsDeleted { get; set; }
       public required string CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation Properties
        [InverseProperty("DestinationAccount")]
        public ICollection<AccountTransaction>? IncomingTransactions { get; set; }

        [InverseProperty("OriginAccount")]
        public ICollection<AccountTransaction>? OutgoingTransactions { get; set; }
        public ICollection<Beneficiary>? Beneficiaries { get; set; }
    }
}