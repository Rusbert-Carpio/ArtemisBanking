using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.Dtos.User;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Application.Dtos.User;
using ArtemisBanking.Infrastructure.Identity.Entities;
using ArtemisBanking.Infrastructure.Identity.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ArtemisBanking.Infraestructure.Identity.Services
{
    public class AccountServiceForWebApp : ApplicationUserService, IAccountServiceForWebApp
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;

        public AccountServiceForWebApp(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<ApplicationUserService> logger,
            IEmailService emailService,
            IHttpContextAccessor httpContextAccessor, IConfiguration configuration )
            : base(userManager, signInManager, logger, emailService, httpContextAccessor, configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ApplicationUserDto> AuthenticateAsync(LoginRequestDto dto)
        {
            ApplicationUserDto response = new()
            {
                HasError = false,
                Errors = []
            };

            var user = await _userManager.FindByNameAsync(dto.UserName);

            if (user == null || user.IsDeleted)
            {
                response.HasError = true;
                response.Errors.Add("Usuario o contraseña incorrectos.");
                return response;
            }

            if (!user.IsActive)
            {
                response.HasError = true;
                response.Errors.Add("Su cuenta está inactiva. Active su cuenta mediante el enlace enviado a su correo electrónico.");
                return response;
            }

            var result = await _signInManager.PasswordSignInAsync(user.UserName, dto.Password, false, true);

            if (!result.Succeeded)
            {
                response.HasError = true;
                response.Errors.Add(result.IsLockedOut
                    ? "Cuenta bloqueada por múltiples intentos fallidos. Intente en 10 minutos."
                    : "Usuario o contraseña incorrectos.");
                return response;
            }

            var roles = await _userManager.GetRolesAsync(user);

            response.Id = user.Id;
            response.FirstName = user.FirstName;
            response.LastName = user.LastName;
            response.Identification = user.Identification;
            response.Email = user.Email ?? "";
            response.UserName = user.UserName ?? "";
            response.UserType = roles.FirstOrDefault();
            response.IsActive = user.IsActive;

            return response;
        }

        public async Task SignOutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}