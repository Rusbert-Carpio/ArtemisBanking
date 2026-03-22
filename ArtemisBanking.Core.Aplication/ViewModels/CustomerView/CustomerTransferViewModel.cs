using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerTransferViewModel
    {
        [Required(ErrorMessage = "Debes seleccionar una cuenta origen.")]
        [Display(Name = "Cuenta origen")]
        public string? OriginAccountNumber { get; set; }

        [Required(ErrorMessage = "Debes seleccionar un beneficiario.")]
        [Display(Name = "Beneficiario")]
        public int BeneficiaryId { get; set; }

        [Required(ErrorMessage = "Debes ingresar un monto.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Debes ingresar un monto válido.")]
        [Display(Name = "Monto")]
        public decimal Amount { get; set; }

        public string? DestinationAccountNumber { get; set; }
        public string? BeneficiaryName { get; set; }

        public List<SelectListItem>? OriginAccounts { get; set; }
        public List<SelectListItem>? Beneficiaries { get; set; }
    }
}