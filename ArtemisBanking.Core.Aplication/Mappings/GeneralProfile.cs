using AutoMapper;
using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.ViewModels;

namespace ArtemisBanking.Core.Aplication.Mappings
{
    public class GeneralProfile : Profile
    {
        public GeneralProfile()
        {
            #region ApplicationUser
            //CreateMap<ApplicationUser, ApplicationUserDto>().ReverseMap();
            //CreateMap<ApplicationUser, ApplicationUserViewModel>()
            //    .ForMember(dest => dest.Password, opt => opt.Ignore())
            //    .ForMember(dest => dest.ConfirmPassword, opt => opt.Ignore())
            //    .ForMember(dest => dest.ProfilePicture, opt => opt.Ignore())
            //    .ReverseMap()
            //    .ForMember(dest => dest.Posts, opt => opt.Ignore())
            //    .ForMember(dest => dest.Comments, opt => opt.Ignore())
            //    .ForMember(dest => dest.Reactions, opt => opt.Ignore());
            #endregion

        }
    }
}