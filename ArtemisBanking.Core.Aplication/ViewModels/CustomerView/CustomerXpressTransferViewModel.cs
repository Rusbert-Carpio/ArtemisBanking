using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerXpressTransferViewModel
    {
        [Required(ErrorMessage = "Debes seleccionar una cuenta de origen.")]
        [Display(Name = "Cuenta de origen")]
        public string OriginAccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes ingresar la cuenta destino.")]
        [Display(Name = "Cuenta destino")]
        public string DestinationAccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes ingresar un monto.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Debes ingresar un monto válido.")]
        [Display(Name = "Monto")]
        public decimal Amount { get; set; }

        public string DestinationAccountHolder { get; set; } = string.Empty;

        [ValidateNever]
        public List<SelectListItem> OriginAccounts { get; set; } = new();
    }
}