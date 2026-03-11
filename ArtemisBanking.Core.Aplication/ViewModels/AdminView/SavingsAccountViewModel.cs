using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.ViewModels
{
    public class SavingsAccountViewModel
    {
        public int? Id { get; set; }
        public string? AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public string? AccountType { get; set; }  
        public string? Status { get; set; }
        public string? CustomerFullName { get; set; }

        [Required(ErrorMessage = "El cliente es requerido.")]
        public required string CustomerId { get; set; }

        // Solo aplica en creación de cuenta principal cuando se crea el cliente
        public decimal InitialDeposit { get; set; }
        public decimal AdditionalDeposit { get; set; }

        public bool HasError { get; set; }
        public List<string>? Errors { get; set; }
    }
}