using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.ViewModels
{
    public class CreditCardViewModel
    {
        public int? Id { get; set; }
        public string? CardNumber { get; set; }
        public string? LastFourDigits { get; set; }
        public string? ExpirationDate { get; set; }
        public string? Status { get; set; }
        public string? CustomerFullName { get; set; }
        public decimal CurrentDebit { get; set; }
        public decimal AvailableBalance { get; set; }

        [Required(ErrorMessage = "El cliente es requerido.")]
        public string? CustomerId { get; set; }

        [Required(ErrorMessage = "El límite de crédito es requerido.")]
        [Range(1, double.MaxValue, ErrorMessage = "El límite debe ser mayor a 0.")]
        public decimal CreditLimit { get; set; }

        [Required(ErrorMessage = "El día de corte es requerido.")]
        [Range(1, 28, ErrorMessage = "El día debe estar entre 1 y 28.")]
        public int CutDay { get; set; }

        public bool HasError { get; set; }
        public List<string> Errors { get; set; } = [];
    }
}