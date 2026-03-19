using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.Loan
{
    public class PayLoanInstallmentDto
    {
        [Required]
        [StringLength(9, MinimumLength = 9)]
        public required string OriginAccountNumber { get; set; }

        [Required]
        [StringLength(9, MinimumLength = 9)]
        public required string loanNumber { get; set; }

        [Required]
        public required decimal amount { get; set; }

        public required string TellerId { get; set; }

    }
}
