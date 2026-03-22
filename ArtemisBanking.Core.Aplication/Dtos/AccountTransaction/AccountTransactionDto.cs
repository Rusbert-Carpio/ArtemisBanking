using ArtemisBanking.Core.Aplication.Dtos.Loan;
using ArtemisBanking.Core.Aplication.Dtos.SavingsAccount;
using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction
{
    public class AccountTransactionDto : IDefaultEntity
    {
        // PK
        public int Id { get; set; }

        // FK
        public required int DestinationAccountId { get; set; }              // Must Be required (Beneficiary)
        public required int OriginAccountId { get; set; }                   // Must Be required
        public int? BankLoanId { get; set; }                                // Optional Because all transactions are not for Loans
        public string? TellerId { get; set; }                               // FK to AppUser | Optional Because all transactions are not performed by a Teller

        // Properties
        public required decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string? MovementType { get; set; }
        public string? Status { get; set; } 
        public string? OperationType { get; set; }
        public string? Origin { get; set; }  
        public string? Beneficiary { get; set; }
        public string? Description { get; set; }

        // Inherited
        public bool IsDeleted { get; set; }
        public required string CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation Properties
        [ForeignKey("DestinationAccountId")]
        public SavingsAccountDto? DestinationAccount { get; set; }

        [ForeignKey("OriginAccountId")]
        public SavingsAccountDto? OriginAccount { get; set; }

        [ForeignKey("BankLoanId")]
        public LoanDto? Loan { get; set; }
    }
}
