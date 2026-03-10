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
        public required int Id { get; set; }

        // FK
        public required string CustomerId { get; set; }         // FK to AppUser (Role: Customer)
        public required string AdminId { get; set; }            // FK to AppUser (Role: Admin)

        // Properties
        public required string LoanNumber { get; set; }         // Must Be 9 digits, Unique
        public required decimal Capital { get; set; }           // Capital amount approved
        public required decimal MonthlyMayment { get; set; }    // Installments
        public required int TermInMonths { get; set; }          // duration (6 - 60 months)
        public required decimal InterestRate { get; set; }      // Anual interest porcentage (Ej: 12% Interes anual)
        public required decimal TotalAmountToPay { get; set; }

        public LoanStatus Status { get; set; }

        // Inherited
        public bool IsDeleted { get; set; }
        public string CreatedById { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }

        // Navigation Properties
        public ICollection<LoanInstallment> Installments { get; set; } = new List<LoanInstallment>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}