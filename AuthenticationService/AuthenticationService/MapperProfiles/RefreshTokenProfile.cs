using AuthenticationService.Core.DataTransferObjects;
using AuthenticationService.DataBase.Entities;
using AutoMapper;

namespace AuthenticationService.MapperProfiles
{
    public class RefreshTokenProfile : Profile
    {
        public RefreshTokenProfile()
        {
            CreateMap<RefreshToken, RefreshTokenDTO>();
            CreateMap<RefreshTokenDTO, RefreshToken>();
        }
    }
}
