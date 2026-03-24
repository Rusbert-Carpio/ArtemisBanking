using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerCashAdvanceViewModel
    {
        [Required(ErrorMessage = "Debes seleccionar una cuenta destino.")]
        [Display(Name = "Cuenta destino")]
        public string DestinationAccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes seleccionar una tarjeta.")]
        [Display(Name = "Tarjeta de crédito")]
        public string CreditCardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes ingresar un monto.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Debes ingresar un monto válido.")]
        [Display(Name = "Monto")]
        public decimal Amount { get; set; }

        public decimal CurrentDebit { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal InterestRateApplied { get; set; }
        public decimal TotalDebtAfterAdvance { get; set; }

        [ValidateNever]
        public List<SelectListItem> DestinationAccounts { get; set; } = new();

        [ValidateNever]
        public List<SelectListItem> CreditCards { get; set; } = new();
    }
}