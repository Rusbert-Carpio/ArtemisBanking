using ArtemisBanking.Core.Aplication.Dtos.TellerDTOs;

namespace ArtemisBanking.Core.Aplication.Interfaces.Services
{
    public interface ITellerDashboardService
    {
        Task<TellerDashboardDto> GetDashboardAsync(string? loggedUserId = null);
    }
}