
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Aplication.ViewModels
{
    public class ApplicationUserViewModel
    {
        public string? Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "El apellido es requerido.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "La cédula es requerida.")]
        public string Identification { get; set; }

        [Required(ErrorMessage = "El correo es requerido.")]
        [EmailAddress(ErrorMessage = "Correo no válido.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El usuario es requerido.")]
        public string UserName { get; set; }

        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
        [DataType(DataType.Password)]
        public string? ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un tipo de usuario.")]
        public string? UserType { get; set; }

        public decimal InitialAmount { get; set; }
        public decimal AdditionalAmount { get; set; }

        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
