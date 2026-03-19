using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerLoanPaymentViewModel
    {
        [Required(ErrorMessage = "Debes seleccionar una cuenta origen.")]
        [Display(Name = "Cuenta origen")]
        public string OriginAccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes seleccionar un préstamo.")]
        [Display(Name = "Préstamo")]
        public string LoanNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes ingresar un monto.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Debes ingresar un monto válido.")]
        [Display(Name = "Monto a pagar")]
        public decimal Amount { get; set; }

        public decimal PendingAmount { get; set; }
        public decimal MonthlyPayment { get; set; }

        public List<SelectListItem> OriginAccounts { get; set; } = new();
        public List<SelectListItem> Loans { get; set; } = new();
    }
}