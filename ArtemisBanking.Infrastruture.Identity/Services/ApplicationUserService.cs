using AutoMapper;
using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels;
using ArtemisBanking.Core.Application.ViewModels;
using ArtemisBanking.Infrastructure.Identity.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace ArtemisBanking.Infrastructure.Identity.Services
{
    public class ApplicationUserService : IApplicationUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;

        public ApplicationUserService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IHttpContextAccessor httpContextAccessor,
            IMapper mapper,
            IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
            _emailService = emailService;
        }
        public async Task<ApplicationUserDto> GetByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null || user.IsDeleted) return null;

            var dto = _mapper.Map<ApplicationUserDto>(user);
            var roles = await _userManager.GetRolesAsync(user);
            dto.UserType = roles.FirstOrDefault();
            return dto;
        }

        public async Task<ApplicationUserDto> GetByUserNameAsync(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null || user.IsDeleted) return null;

            var dto = _mapper.Map<ApplicationUserDto>(user);
            var roles = await _userManager.GetRolesAsync(user);
            dto.UserType = roles.FirstOrDefault();
            return dto;
        }

        public async Task<List<ApplicationUserDto>> GetAllAsync()
        {
            var users = _userManager.Users
                .Where(u => !u.IsDeleted)
                .OrderByDescending(u => u.CreatedDate)
                .ToList();

            var result = new List<ApplicationUserDto>();
            foreach (var user in users)
            {
                var dto = _mapper.Map<ApplicationUserDto>(user);
                var roles = await _userManager.GetRolesAsync(user);
                dto.UserType = roles.FirstOrDefault();
                result.Add(dto);
            }
            return result;
        }

        public async Task<List<ApplicationUserDto>> GetAllActiveAsync()
        {
            var users = _userManager.Users
                .Where(u => !u.IsDeleted && u.IsActive)
                .OrderByDescending(u => u.CreatedDate)
                .ToList();

            var result = new List<ApplicationUserDto>();
            foreach (var user in users)
            {
                var dto = _mapper.Map<ApplicationUserDto>(user);
                var roles = await _userManager.GetRolesAsync(user);
                dto.UserType = roles.FirstOrDefault();
                result.Add(dto);
            }
            return result;
        }

        public async Task<bool> UserNameExistsAsync(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            return user != null && !user.IsDeleted;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user != null && !user.IsDeleted;
        }


        public async Task<ApplicationUserDto> LoginAsync(LoginViewModel vm)
        {
            var user = await _userManager.FindByNameAsync(vm.UserName);

            if (user == null || user.IsDeleted)
                throw new Exception("Usuario o contraseña incorrectos.");

            if (!user.IsActive)
                throw new Exception("Su cuenta está inactiva. Active su cuenta mediante el enlace enviado a su correo electrónico.");

            var result = await _signInManager
                .PasswordSignInAsync(user, vm.Password, false, false);

            if (!result.Succeeded)
                throw new Exception("Usuario o contraseña incorrectos.");

            var dto = _mapper.Map<ApplicationUserDto>(user);
            var roles = await _userManager.GetRolesAsync(user);
            dto.UserType = roles.FirstOrDefault();
            return dto;
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task CreateUserAsync(ApplicationUserViewModel vm)
        {
            if (await UserNameExistsAsync(vm.UserName))
                throw new Exception("Ya existe un usuario con ese nombre de usuario.");

            if (await EmailExistsAsync(vm.Email))
                throw new Exception("Ya existe un usuario con ese correo electrónico.");

            var loggedUser = await GetLoggedUserAsync();

            var user = new ApplicationUser
            {
                //Id = vm.Id,
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Identification = vm.Identification,
                UserName = vm.UserName,
                Email = vm.Email,
                IsActive = false,
                IsDeleted = false,
                CreatedDate = DateTime.UtcNow,
                CreatedById = loggedUser?.Id ?? "system",
                ParentApplicationUserId = loggedUser?.Id,
                ActivationToken = Guid.NewGuid().ToString()
            };

            var result = await _userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Error al crear usuario: {errors}");
            }

            await _userManager.AddToRoleAsync(user, vm.UserType);

            await _emailService.SendActivationEmailAsync(
                user.Email, user.UserName, user.ActivationToken);
        }

        public async Task UpdateUserAsync(ApplicationUserViewModel vm)
        {
            var user = await _userManager.FindByIdAsync(vm.Id);
            if (user == null || user.IsDeleted)
                throw new Exception("Usuario no encontrado.");

            var byUsername = await _userManager.FindByNameAsync(vm.UserName);
            if (byUsername != null && byUsername.Id != vm.Id && !byUsername.IsDeleted)
                throw new Exception("Ya existe otro usuario con ese nombre de usuario.");

            var byEmail = await _userManager.FindByEmailAsync(vm.Email);
            if (byEmail != null && byEmail.Id != vm.Id && !byEmail.IsDeleted)
                throw new Exception("Ya existe otro usuario con ese correo electrónico.");

            user.FirstName = vm.FirstName;
            user.LastName = vm.LastName;
            user.Identification = vm.Identification;
            user.Email = vm.Email;
            user.UserName = vm.UserName;

            if (!string.IsNullOrWhiteSpace(vm.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passResult = await _userManager.ResetPasswordAsync(user, token, vm.Password);
                if (!passResult.Succeeded)
                {
                    var errors = string.Join(", ", passResult.Errors.Select(e => e.Description));
                    throw new Exception($"Error al cambiar contraseña: {errors}");
                }
            }

            await _userManager.UpdateAsync(user);
        }

        public async Task ChangeStatusAsync(string id)
        {
            var loggedUser = await GetLoggedUserAsync();
            if (loggedUser?.Id == id)
                throw new Exception("No puede modificar el estado de su propia cuenta.");

            var user = await _userManager.FindByIdAsync(id);
            if (user == null || user.IsDeleted)
                throw new Exception("Usuario no encontrado.");

            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);
        }

        public async Task ActivateAccountAsync(string token)
        {
            var user = _userManager.Users
                .FirstOrDefault(u => u.ActivationToken == token && !u.IsDeleted);

            if (user == null)
                throw new Exception("Token de activación inválido.");

            user.IsActive = true;
            user.EmailConfirmed = true;
            user.ActivationToken = null;

            await _userManager.UpdateAsync(user);
        }

        public async Task RequestPasswordResetAsync(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null || user.IsDeleted)
                throw new Exception("No existe un usuario con ese nombre de usuario.");

            user.IsActive = false;
            user.PasswordResetToken = Guid.NewGuid().ToString();
            user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(24);

            await _userManager.UpdateAsync(user);

            await _emailService.SendPasswordResetEmailAsync(
                user.Email, user.UserName, user.PasswordResetToken);
        }

        public async Task ResetPasswordAsync(ResetPasswordViewModel vm)
        {
            var user = _userManager.Users
                .FirstOrDefault(u => u.PasswordResetToken == vm.Token && !u.IsDeleted);

            if (user == null)
                throw new Exception("Token inválido o expirado.");

            if (user.PasswordResetTokenExpiry.HasValue &&
                user.PasswordResetTokenExpiry.Value < DateTime.UtcNow)
                throw new Exception("El token ha expirado. Por favor, solicite uno nuevo.");

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, resetToken, vm.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Error al cambiar contraseña: {errors}");
            }

            user.IsActive = true;
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiry = null;

            await _userManager.UpdateAsync(user);
        }
        public async Task<ApplicationUserDto> GetLoggedUserAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null) return null;
            return await GetByIdAsync(userId);
        }
    }
}
