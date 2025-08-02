using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UserService.Abstractions.PersistenceAbstractions;
using UserService.Core.Abstractions;
using UserService.Core.DTOs;
using UserService.DataBase.Entities;

namespace UserService.Buisness.Services
{
    public class UserServiceImpl : IUserService
    {
        private readonly IUnitOfWork unitOfWork; 
        private readonly IMapper mapper;
        public UserServiceImpl(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
         
        public async Task<int> CreateUserAsync(UserDTO dto)
        {
            await unitOfWork.Users.AddAsync(mapper.Map<User>(dto));
            return await unitOfWork.Commit();
        }

        public async Task<int> DeleteUserAsync(UserDTO dto)
        {
            unitOfWork.Users.Remove(mapper.Map<User>(dto));
            return await unitOfWork.Commit();
        }

        public async Task<UserDTO> GetUserByIdAsNoTrackingAsync(int AccountId)
        {
            var ent = await unitOfWork.Users.FindBy(x=>x.AccountId.Equals(AccountId)).AsNoTracking().FirstOrDefaultAsync();
            return mapper.Map<UserDTO>(ent);
        }
    }
}
