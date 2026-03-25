using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtemisBanking.Core.Domain.Entities
{
    public class AccountTransaction : IDefaultEntity
    {
        public int Id { get; set; }

        public int? DestinationAccountId { get; set; }
        public int? OriginId { get; set; }
        public int? BankLoanId { get; set; }
        public int? CreditCardId { get; set; }

        public required decimal Amount { get; set; }
        public MovementType? MovementType { get; set; }
        public required TransactionStatus Status { get; set; }
        public required OperationType OperationType { get; set; }
        public string? Origin { get; set; }
        public string? Beneficiary { get; set; }
        public string? Description { get; set; }

        public bool IsDeleted { get; set; }
        public required string CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }

        [ForeignKey("DestinationAccountId")]
        public SavingAccount? DestinationAccount { get; set; }

        [ForeignKey("OriginId")]
        public SavingAccount? OriginAccount { get; set; }

        [ForeignKey("BankLoanId")]
        public Loan? Loan { get; set; }

        [ForeignKey("CreditCardId")]
        public CreditCard? CreditCard { get; set; }
    }
}