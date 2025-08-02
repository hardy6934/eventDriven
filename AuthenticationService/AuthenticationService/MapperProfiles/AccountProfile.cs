using AuthenticationService.Core.DataTransferObjects;
using AuthenticationService.DataBase.Entities;
using AuthenticationService.Models.RequestModels;
using AutoMapper;

namespace AuthenticationService.MapperProfiles
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {
            CreateMap<Account, AccountDTO>()
                .ForMember(dto=>dto.Password, opt=>opt.MapFrom(ent=>ent.PasswordHash))
                .ForMember(dto=>dto.RoleDTO, opt=>opt.MapFrom(ent=>ent.Role));
            CreateMap<AccountDTO, Account>().ForMember(dto => dto.PasswordHash, opt => opt.MapFrom(ent => ent.Password));


            CreateMap<AuthenticationRequestModel, AccountDTO>();

            CreateMap<RegistrationRequestModel, AccountDTO>();

        }
    }
}
