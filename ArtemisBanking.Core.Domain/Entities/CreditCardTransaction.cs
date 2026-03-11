using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.SharedInterfaces;

namespace ArtemisBanking.Core.Domain.Entities
{
    /// <summary> 
    /// <b>Funcion:</b> representar y registrar cada uno de los consumos (compras) y avances de efectivo 
    /// realizados con una tarjeta de crédito.
    /// 
    /// <b>Sinónimo u otra opción para nombrarla:</b> CardSpending
    /// 
    /// </summary>
    public class CreditCardTransaction : IDefaultEntity
    {
        // PK
        public int Id { get; set; }

        // FK
        public int CreditIdentification { get; set; }
        public int? CommerceId { get; set; }

        // Properties
        public required decimal Amount { get; set; }
        public required string Commerce { get; set; }                         // Or Description
        public required CreditCardTransactionType? Type { get; set; }         // Purchase or CashAdvance
        public required TransactionStatus? Status { get; set; }     

        // Inherited
        public bool IsDeleted { get; set; }
       public required string CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation Properties
        public CreditCard? CreditCard { get; set; }
    }
}