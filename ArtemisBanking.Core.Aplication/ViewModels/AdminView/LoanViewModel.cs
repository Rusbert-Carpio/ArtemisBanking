using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.ViewModels
{
    public class LoanViewModel
    {
        public int? Id { get; set; }
        public string? LoanNumber { get; set; }
        public string? CustomerFullName { get; set; }
        public string? Status { get; set; } 

        [Required(ErrorMessage = "El cliente es requerido.")]
        public required string CustomerId { get; set; }

        [Required(ErrorMessage = "El capital es requerido.")]
        [Range(1, double.MaxValue, ErrorMessage = "El capital debe ser mayor a 0.")]
        public decimal Capital { get; set; }

        [Required(ErrorMessage = "El plazo es requerido.")]
        [Range(6, 60, ErrorMessage = "El plazo debe estar entre 6 y 60 meses.")]
        public int TermInMonths { get; set; }

        [Required(ErrorMessage = "La tasa de interés es requerida.")]
        [Range(0.01, 100, ErrorMessage = "La tasa debe estar entre 0.01% y 100%.")]
        public decimal InterestRate { get; set; }

        public decimal MonthlyPayment { get; set; }
        public decimal TotalAmountToPay { get; set; }

        // Para el control de alto riesgo
        public bool IsHighRisk { get; set; }
        public decimal SystemAverageDebt { get; set; }
        public bool AdminConfirmedHighRisk { get; set; }

        public bool HasError { get; set; }
        public List<string>? Errors { get; set; }
    }
}