using AuthenticationService.Core.DataTransferObjects;
using AuthenticationService.DataBase.Entities;
using AutoMapper;

namespace AuthenticationService.MapperProfiles
{
    public class RoleProfile : Profile
    {
        public RoleProfile()
        {

            CreateMap<Role, RoleDTO>();
            CreateMap<RoleDTO, Role>();

        }
    }
}
