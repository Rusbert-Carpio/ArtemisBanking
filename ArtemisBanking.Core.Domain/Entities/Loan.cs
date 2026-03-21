using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using System.Transactions;

namespace ArtemisBanking.Core.Domain.Entities
{
    /// <summary>
    /// Representa un contrato de préstamo entre un cliente y un administrador, que incluye detalles 
    /// del préstamo como el capital, el importe, el plazo, la tasa de interés y el cronograma de pagos.
    /// </summary>
    /// <remarks>La clase Préstamo incluye propiedades para gestionar información esencial del préstamo,
    /// como un número de préstamo único, el capital aprobado, el importe del pago mensual, el plazo del 
    /// préstamo en meses, la tasa de interés anual y el importe total a pagar. El número de préstamo 
    /// debe ser único y constar de 9 dígitos, y el plazo puede variar de 6 a 60 meses. También mantiene 
    /// un registro de las amortizaciones y las transacciones asociadas al préstamo, lo que permite 
    /// el seguimiento de los calendarios de pagos y la actividad financiera. Esta clase está diseñada 
    /// para su uso en aplicaciones bancarias o financieras para facilitar la gestión de préstamos entre 
    /// clientes y administradores.</remarks>
    public class Loan : IDefaultEntity
    {
        // PK
        public int Id { get; set; }

        // FK
        public string? CustomerId { get; set; }         // FK to AppUser (Role: Customer)
        public string? AdminId { get; set; }            // FK to AppUser (Role: Admin)

        // Properties
        public string? LoanNumber { get; set; }         // Must Be 9 digits, Unique
        public decimal Capital { get; set; }           // Capital amount approved
        public decimal MonthlyMayment { get; set; }    // Installments
        public int TermInMonths { get; set; }          // duration (6 - 60 months)
        public decimal InterestRate { get; set; }      // Anual interest porcentage (Ej: 12% Interes anual)
        public decimal TotalAmountToPay { get; set; }
        public decimal AmountPaid { get; set; } 
        public decimal PendingAmount => TotalAmountToPay - AmountPaid;
        public LoanStatus Status { get; set; }

        // Inherited
        public bool IsDeleted { get; set; }
       public required string CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation Properties
        public ICollection<LoanInstallment>? Installments { get; set; }
        public ICollection<AccountTransaction>? Transactions { get; set; }
    }
}