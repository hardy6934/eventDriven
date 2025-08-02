using AutoMapper;
using UserService.Core.DTOs;
using UserService.DataBase.Entities;

namespace UserService.MappingProfiles
{
    public class UserProfile: Profile
    {
        public UserProfile() {

            CreateMap<UserDTO, User>();
            CreateMap<User, UserDTO>();

        }
    }
}
