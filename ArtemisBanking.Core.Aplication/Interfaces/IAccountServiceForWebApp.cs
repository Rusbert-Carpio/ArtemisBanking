using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.Dtos.User;
using ArtemisBanking.Core.Application.Dtos.User;

namespace ArtemisBanking.Core.Aplication.Interfaces
{
    public interface IAccountServiceForWebApp
    {
        Task<ApplicationUserDto> AuthenticateAsync(LoginRequestDto dto);
        Task SignOutAsync();
    }
}
