using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerCashAdvanceViewModel
    {
        [Required(ErrorMessage = "Debes seleccionar una tarjeta.")]
        [Display(Name = "Tarjeta de crédito")]
        public string CreditCardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes seleccionar una cuenta destino.")]
        [Display(Name = "Cuenta destino")]
        public string DestinationAccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes ingresar un monto.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Debes ingresar un monto válido.")]
        [Display(Name = "Monto")]
        public decimal Amount { get; set; }

        public string CardHolderName { get; set; } = string.Empty;
        public decimal AvailableCredit { get; set; }

        public List<SelectListItem> CreditCards { get; set; } = new();
        public List<SelectListItem> DestinationAccounts { get; set; } = new();
    }
}