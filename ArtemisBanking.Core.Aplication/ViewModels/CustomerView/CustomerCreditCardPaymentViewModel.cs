using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerCreditCardPaymentViewModel
    {
        [Required(ErrorMessage = "Debes seleccionar una cuenta origen.")]
        [Display(Name = "Cuenta origen")]
        public string? OriginAccountNumber { get; set; }

        [Required(ErrorMessage = "Debes seleccionar una tarjeta.")]
        [Display(Name = "Tarjeta de crédito")]
        public string? CreditCardNumber { get; set; }

        [Required(ErrorMessage = "Debes ingresar un monto.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Debes ingresar un monto válido.")]
        [Display(Name = "Monto a pagar")]
        public decimal Amount { get; set; }

        public string? CardHolderName { get; set; }
        public decimal CurrentDebt { get; set; }

        public List<SelectListItem>? OriginAccounts { get; set; }
        public List<SelectListItem>? CreditCards { get; set; }
    }
}