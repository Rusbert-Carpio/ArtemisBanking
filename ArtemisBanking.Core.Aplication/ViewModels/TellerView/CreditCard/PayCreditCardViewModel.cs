using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.ViewModels.TellerView.CreditCard
{
    public class PayCreditCardViewModel
    {
        [Required(ErrorMessage = "Credit card number is required")]
        public string CreditCardNumber { get; set; } = "";

        [Required(ErrorMessage = "Origin account number is required")]
        public string OriginAccountNumber { get; set; } = "";

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        public string TellerId { get; set; } = "";
    }
}
