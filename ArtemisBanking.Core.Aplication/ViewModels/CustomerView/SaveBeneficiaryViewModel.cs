using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class SaveBeneficiaryViewModel
    {
        [Required(ErrorMessage = "Debes ingresar un número de cuenta.")]
        [Display(Name = "Número de cuenta")]
        public string BeneficiaryAccountNumber { get; set; } = string.Empty;
    }
}