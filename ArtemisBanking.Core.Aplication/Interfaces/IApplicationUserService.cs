using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.Dtos.User;
using ArtemisBanking.Core.Aplication.ViewModels;
using ArtemisBanking.Core.Application.ViewModels;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtemisBanking.Core.Aplication.Interfaces
{
    public interface IApplicationUserService
    {
        Task<ApplicationUserDto> GetByIdAsync(string id);
        Task<ApplicationUserDto> GetByUserNameAsync(string userName);
        Task<List<ApplicationUserDto>> GetAllAsync();
        Task<List<ApplicationUserDto>> GetAllActiveAsync();

        Task<OperationResult<bool>> IsTeller(string tellerId);
        Task<OperationResult<bool>> IsCustomer(string customerId);
        Task<OperationResult<bool>> IsAdmin(string AdminId);

        Task<bool> UserNameExistsAsync(string userName);
        Task<bool> EmailExistsAsync(string email);

        //Task<ApplicationUserDto> LoginAsync(LoginViewModel vm);
        //Task LogoutAsync();

        Task CreateUserAsync(ApplicationUserViewModel vm);
        Task UpdateUserAsync(ApplicationUserViewModel vm);
        Task ChangeStatusAsync(string id);
        Task ActivateAccountAsync(string userId, string encodedToken);

        //Task ActivateAccountAsync(string token);
        Task RequestPasswordResetAsync(string userName);
        Task ResetPasswordAsync(ResetPasswordViewModel vm);
        Task<ApplicationUserDto> GetLoggedUserAsync();
    }
}
