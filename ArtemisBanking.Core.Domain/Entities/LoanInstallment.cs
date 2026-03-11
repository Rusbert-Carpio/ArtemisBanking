using ArtemisBanking.Core.Domain.SharedInterfaces;

namespace ArtemisBanking.Core.Domain.Entities
{
    /// <summary>
    /// Representa una cuota de préstamo, incluidos los detalles del pago, la fecha de vencimiento 
    /// y el estado del pago.
    /// </summary>
    /// <remarks>La clase Armotization rastrea el desglose de cada pago del préstamo, incluyendo 
    /// los componentes de capital e intereses, la fecha de vencimiento y si el pago se realizó con retraso. 
    /// También proporciona el saldo restante una vez aplicado el pago. Esta clase se utiliza 
    /// generalmente para administrar y supervisar el cronograma de pagos de un préstamo, lo que 
    /// permite un seguimiento preciso de los saldos pendientes y el historial de pagos.</remarks>
    public class LoanInstallment : IDefaultEntity
    {
        // PK
        public int Id { get; set; }

        // FK
        public int LoanId { get; set; }

        // Properties
        public required DateTime DueDate { get; set; }              // Installment Due Date
        public required decimal PaymentAmount { get; set; }         // Total Amount Customer Must pay in the current Installment: PrincipalPaid + InterestPaid
        public required decimal PrincipalPaid { get; set; }         // Part of Payment that reduces the debt, capital payment without interest
        public required decimal InterestPaid { get; set; }          // Part of Payment that doesnt reduce debt, is just for the company
        public required decimal BalanceAfter { get; set; }          // Remaining Balance without counting InterestPaid
        public required bool IsLate { get; set; }
        public required bool IsPaid { get; set; }

        // Inherited
        public bool IsDeleted { get; set; }
       public required string CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }                   // This can refer to paymentDate

        // Navigation Properties
        public Loan? Loan { get; set; }
    }
}