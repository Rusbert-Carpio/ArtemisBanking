using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.ViewModels.CustomerView
{
    public class CustomerLoanPaymentViewModel
    {
        [Required(ErrorMessage = "Debes seleccionar una cuenta de origen.")]
        [Display(Name = "Cuenta de origen")]
        public string OriginAccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes seleccionar un préstamo.")]
        [Display(Name = "Préstamo")]
        public string LoanNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes ingresar un monto.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Debes ingresar un monto válido.")]
        [Display(Name = "Monto")]
        public decimal Amount { get; set; }

        public decimal Capital { get; set; }
        public decimal MonthlyMayment { get; set; }
        public int TermInMonths { get; set; }
        public decimal InterestRate { get; set; }
        public decimal TotalAmountToPay { get; set; }
        public string LoanStatus { get; set; } = string.Empty;

        [ValidateNever]
        public List<SelectListItem> OriginAccounts { get; set; } = new();
        public List<SelectListItem> Loans { get; set; } = new();
    }
}