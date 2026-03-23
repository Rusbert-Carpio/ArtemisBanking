using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerTransferViewModel
    {
        [Required(ErrorMessage = "Debes seleccionar una cuenta de origen.")]
        [Display(Name = "Cuenta de origen")]
        public string OriginAccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes seleccionar un beneficiario.")]
        [Display(Name = "Beneficiario")]
        public int BeneficiaryId { get; set; }

        [Required(ErrorMessage = "Debes ingresar un monto.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Debes ingresar un monto válido.")]
        [Display(Name = "Monto")]
        public decimal Amount { get; set; }

        public string DestinationAccountNumber { get; set; } = string.Empty;
        public string BeneficiaryName { get; set; } = string.Empty;

        [ValidateNever]
        public List<SelectListItem> OriginAccounts { get; set; } = new();

        [ValidateNever]
        public List<SelectListItem> Beneficiaries { get; set; } = new();
    }
}