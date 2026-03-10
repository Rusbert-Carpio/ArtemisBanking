using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Application.Dtos.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtemisBanking.Core.Aplication.Interfaces
{
    public interface IAccountServiceForWebApi
    {
        Task<LoginResponseForApiDto> AuthenticateAsync(LoginRequestDto dto);

    }
}
