using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerExpressTransferViewModel
    {
        [Required(ErrorMessage = "Debes seleccionar una cuenta origen.")]
        [Display(Name = "Cuenta origen")]
        public string OriginAccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes ingresar una cuenta destino.")]
        [StringLength(9, MinimumLength = 9, ErrorMessage = "La cuenta destino debe tener 9 dígitos.")]
        [Display(Name = "Cuenta destino")]
        public string DestinationAccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes ingresar un monto.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Debes ingresar un monto válido.")]
        [Display(Name = "Monto")]
        public decimal Amount { get; set; }

        public string DestinationAccountHolder { get; set; } = string.Empty;

        public List<SelectListItem> OriginAccounts { get; set; } = new();
    }
}