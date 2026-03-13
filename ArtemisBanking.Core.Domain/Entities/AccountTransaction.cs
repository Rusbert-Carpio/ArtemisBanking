using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using System.ComponentModel.DataAnnotations.Schema;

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
        public int Id { get; set; }

        // FK
        public int? DestinationAccountId { get; set; }             
        public int OriginId { get; set; }                 
        public int? BankLoanId { get; set; }    
        public int? CreditCardId { get; set; }                      

        // Properties
        public required decimal Amount { get; set; }
        public MovementType? MovementType { get; set; }
        public required TransactionStatus Status { get; set; } 
        public required OperationType OperationType { get; set; }
        public string? Origin { get; set; }
        public string? Beneficiary {  get; set; }
        public string? Description { get; set; }

        // Inherited
        public bool IsDeleted { get; set; }
       public required string CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation Properties
        [ForeignKey("DestinationAccountId")]
        public SavingAccount? DestinationAccount { get; set; }

        [ForeignKey("OriginAccountId")]
        public SavingAccount? OriginAccount { get; set; }

        [ForeignKey("BankLoanId")]
        public Loan? Loan { get; set; }
        public CreditCard? CreditCard { get; set; }
    }
}