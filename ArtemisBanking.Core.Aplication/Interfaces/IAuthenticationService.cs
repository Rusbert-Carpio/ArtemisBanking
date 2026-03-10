using ArtemisBanking.Core.Aplication.Dtos.User;
using ArtemisBanking.Core.Aplication.ViewModels;

namespace ArtemisBanking.Core.Aplication.Interfaces
{
    public interface IAuthenticationService
    {
        Task<ApplicationUserDto> GetLoggedInUserAsync();
    }
}
