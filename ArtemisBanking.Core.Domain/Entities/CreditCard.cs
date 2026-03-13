using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using System.Net.NetworkInformation;

namespace ArtemisBanking.Core.Domain.Entities
{
    /// <summary>
    /// Representa una tarjeta de crédito asociada a un cliente, incluyendo detalles como el número 
    /// de tarjeta, el límite de crédito y la fecha de vencimiento.
    /// </summary>
    /// <remarks>Esta clase se utiliza para gestionar la información de las tarjetas de crédito de 
    /// los clientes e incluye propiedades para rastrear el estado y las transacciones de la tarjeta. 
    /// Asegúrese de que el número de tarjeta y el CVC sean únicos y válidos según los formatos 
    /// estándar de tarjetas de crédito.</remarks>
    public class CreditCard : IDefaultEntity
    {
        //PK
        public int Id { get; set; }

        // FK
        public required string CustomerId { get; set; }             // FK to AppUser (Role: Customer)
        public required string AdminId { get; set; }                // FK to AppUser (Role: Admin)

        // Properties
        public required string CardNumber { get; set; }             // 16 digits, Unique
        public required decimal CreditLimit { get; set; }           // Ej: CreditLimit: RD$100,000
        public required decimal CurrentDebit { get; set; }
        public required DateTime ExpirationDate { get; set; }
        public required string CVC { get; set; }                    // 3 digits, Unique
        public required CreditCardStatus? Status { get; set; }

        // Inherited
        public bool IsDeleted { get; set; }
       public required string CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation Properties
        public ICollection<CreditCardTransaction>? CardTransactions { get; set; }
        public ICollection<AccountTransaction>? Transactions { get; set; }

    }
}