using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.ViewModels;

namespace ArtemisBanking.Core.Aplication.Interfaces
{
    public interface IAuthenticationService
    {
        Task<ApplicationUserDto> GetLoggedInUserAsync();
    }
}
