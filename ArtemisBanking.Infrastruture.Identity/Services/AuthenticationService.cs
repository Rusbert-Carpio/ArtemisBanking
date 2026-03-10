using ArtemisBanking.Core.Aplication.Dtos.User;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels;
using ArtemisBanking.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace ArtemisBanking.Infrastructure.Identity.Services
{ 
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IApplicationUserService _engine;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthenticationService(IHttpContextAccessor httpContextAccessor,
            UserManager<ApplicationUser> userManager, IApplicationUserService engine,
            SignInManager<ApplicationUser> signInManager)
        {
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
            _engine = engine;
            _signInManager = signInManager;
        }

        public async Task<ApplicationUserDto> GetLoggedInUserAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                throw new InvalidOperationException("User not found");
            }

            return await _engine.GetByIdAsync(userId);
        }
    }
}
