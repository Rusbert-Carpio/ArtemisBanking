using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.SharedInterfaces;

namespace ArtemisBanking.Core.Domain.Entities
{
    /// <summary>
    /// Representa una transacción financiera entre cuentas, detallando las cuentas involucradas, 
    /// el monto y el tipo de operación.
    /// </summary>
    /// <remarks>Esta clase encapsula los detalles esenciales de una transacción, incluyendo las cuentas de 
    /// origen y destino, el importe involucrado y el tipo de operación realizada. Es importante tener en 
    /// cuenta que las propiedades DestinationAccountId y OriginAccountId son obligatorias, mientras que 
    /// BankLoanId y TellerId son opcionales, lo que refleja la flexibilidad de los tipos de transacción.</remarks>
    public class AccountTransaction : IDefaultEntity
    {
        // PK
        public required int Id { get; set; }

        // FK
        public required int DestinationAccountId { get; set; }              // Must Be required (Beneficiary)
        public required int OriginAccountId { get; set; }                   // Must Be required
        public int? BankLoanId { get; set; }                                // Optional Because all transactions are not for Loans
        public string? TellerId { get; set; }                               // FK to AppUser | Optional Because all transactions are not performed by a Teller

        // Properties
        public required decimal Amount { get; set; }
        public MovementType? TransactionType { get; set; }
        public required TransactionStatus Status { get; set; }
        public required OperationType OperationType { get; set; }
        public string? Description { get; set; }

        // Inherited
        public bool IsDeleted { get; set; }
        public string CreatedById { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }

        // Navigation Properties

        public SavingAccount? DestinationAccount { get; set; }
        public SavingAccount? OriginAccount { get; set; }
        public Loan? Loan { get; set; }
    }
}