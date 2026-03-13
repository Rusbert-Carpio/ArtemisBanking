using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.Dtos.User;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels;
using ArtemisBanking.Core.Application.ViewModels;
using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using ArtemisBanking.Infrastructure.Identity.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Text;

namespace ArtemisBanking.Infrastructure.Identity.Services
{
    public class ApplicationUserService : IApplicationUserService
    {
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly SignInManager<ApplicationUser> _signInManager;
        protected readonly ILogger<ApplicationUserService> _logger;
        protected readonly IEmailService _emailService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApplicationUserService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<ApplicationUserService> logger,
            IEmailService emailService,
            IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _emailService = emailService;
        }
        public async Task<ApplicationUserDto> GetByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null || user.IsDeleted) return null;

            var roles = await _userManager.GetRolesAsync(user);
            return MapToDto(user, roles.FirstOrDefault());
        }

        public async Task<ApplicationUserDto> GetByUserNameAsync(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null || user.IsDeleted) return null;

            var roles = await _userManager.GetRolesAsync(user);
            return MapToDto(user, roles.FirstOrDefault());
        }

        public async Task<List<ApplicationUserDto>> GetAllAsync()
        {
            var users = _userManager.Users
                .Where(u => !u.IsDeleted)
                .OrderByDescending(u => u.CreatedDate)
                .ToList();

            return await MapUsersWithRolesAsync(users);
        }

        public async Task<List<ApplicationUserDto>> GetAllActiveAsync()
        {
            var users = _userManager.Users
                .Where(u => !u.IsDeleted && u.IsActive)
                .OrderByDescending(u => u.CreatedDate)
                .ToList();

            return await MapUsersWithRolesAsync(users);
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
        public async Task CreateUserAsync(ApplicationUserViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.UserType))
                throw new Exception("Debe seleccionar un tipo de usuario.");

            if (await UserNameExistsAsync(vm.UserName))
                throw new Exception("Ya existe un usuario con ese nombre de usuario.");

            if (await EmailExistsAsync(vm.Email))
                throw new Exception("Ya existe un usuario con ese correo electrónico.");

            var loggedUser = await GetLoggedUserAsync();

            bool isCustomer = vm.UserType == "Customer";

            var user = new ApplicationUser
            {
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Identification = vm.Identification,
                UserName = vm.UserName,
                Email = vm.Email,
                IsActive = !isCustomer,
                EmailConfirmed = !isCustomer, 
                IsDeleted = false,
                CreatedDate = DateTime.UtcNow,
                CreatedById = loggedUser?.Id ?? "system",
                ParentApplicationUserId = loggedUser?.Id
            };

            var result = await _userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Error al crear usuario: {errors}");
            }

            await _userManager.AddToRoleAsync(user, vm.UserType);

            if (isCustomer)
            {
                var rawToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(rawToken));
                //Activar despues que este listo el gmail
                //await _emailService.SendActivationEmailAsync(
                //    user.Email, user.UserName, user.Id, encodedToken);
            }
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
        public async Task ActivateAccountAsync(string userId, string encodedToken)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                throw new Exception("Token de activación inválido.");

            var rawToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(encodedToken));

            var result = await _userManager.ConfirmEmailAsync(user, rawToken);
            if (!result.Succeeded)
                throw new Exception("Token de activación inválido o expirado.");

            user.IsActive = true;
            await _userManager.UpdateAsync(user);
        }

        public async Task RequestPasswordResetAsync(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null || user.IsDeleted)
                throw new Exception("No existe un usuario con ese nombre de usuario.");

            user.IsActive = false;
            await _userManager.UpdateAsync(user);

            var rawToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(rawToken));

            //Activar despues que este listo el gmail
            //await _emailService.SendPasswordResetEmailAsync(
            //    user.Email, user.UserName, user.Id, encodedToken);
        }

        public async Task ResetPasswordAsync(ResetPasswordViewModel vm)
        {
            var user = await _userManager.FindByIdAsync(vm.UserId);
            if (user == null || user.IsDeleted)
                throw new Exception("Usuario no encontrado.");

            var rawToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(vm.Token));

            var result = await _userManager.ResetPasswordAsync(user, rawToken, vm.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Token inválido o expirado: {errors}");
            }

            user.IsActive = true;
            await _userManager.UpdateAsync(user);
        }

        protected ApplicationUserDto MapToDto(ApplicationUser user, string? role = null)
        {
            return new ApplicationUserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Identification = user.Identification,
                Email = user.Email,
                UserName = user.UserName,
                UserType = role,
                IsActive = user.IsActive,
                IsDeleted = user.IsDeleted,
                CreatedById = user.CreatedById,
                CreatedDate = user.CreatedDate,
                ParentApplicationUserId = user.ParentApplicationUserId
            };
        }

        public async Task<ApplicationUserDto> GetLoggedUserAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null) return null;
            return await GetByIdAsync(userId);
        }

        public async Task<OperationResult<bool>> IsAdmin(string AdminId)
        {
            OperationResult<bool> response = new();
            try
            {
                var admin = await _userManager.FindByIdAsync(AdminId);

                if (admin == null)
                {
                    response.Success = false;
                    response.Messages.Add("Admin user not found.");
                    return response;
                }

                var rolesList = await _userManager.GetRolesAsync(admin);

                if (rolesList == null || !rolesList.Contains(Roles.Admin.ToString()))
                {
                    response.Success = false;
                    response.Messages.Add("User not authorized");
                    return response;
                }

                response.Success = true;
                response.Data = true;
                return response;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                response.Success = false;
                response.Data = false;
                return response;
            }
        }

        public async Task<OperationResult<bool>> IsCustomer(string customerId)
        {
            OperationResult<bool> response = new();
            try
            {
                var user = await _userManager.FindByIdAsync(customerId);

                if (user == null)
                {
                    response.Success = false;
                    response.Messages.Add("Customer user not found.");
                    return response;
                }

                var rolesList = await _userManager.GetRolesAsync(user);

                if (rolesList == null || !rolesList.Contains(Roles.Customer.ToString()))
                {
                    response.Success = false;
                    response.Messages.Add("User not authorized");
                    return response;
                }

                response.Success = true;
                response.Data = true;
                return response;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                response.Success = false;
                response.Data = false;
                return response;
            }
        }

        public async Task<OperationResult<bool>> IsTeller(string tellerId)
        {
            OperationResult<bool> response = new();
            try
            {
                var user = await _userManager.FindByIdAsync(tellerId);

                if (user == null)
                {
                    response.Success = false;
                    response.Messages.Add("Teller user not found.");
                    return response;
                }

                var rolesList = await _userManager.GetRolesAsync(user);

                if (rolesList == null || !rolesList.Contains(Roles.Teller.ToString()))
                {
                    response.Success = false;
                    response.Messages.Add("User not authorized");
                    return response;
                }

                response.Success = true;
                response.Data = true;
                return response;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                response.Success = false;
                response.Data = false;
                return response;
            }
        }

        private async Task<List<ApplicationUserDto>> MapUsersWithRolesAsync(List<ApplicationUser> users)
        {
            var result = new List<ApplicationUserDto>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(MapToDto(user, roles.FirstOrDefault()));
            }
            return result;
        }
    }
}