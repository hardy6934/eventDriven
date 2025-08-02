using AuthenticationService.Core.Abstractions;
using AuthenticationService.Core.DataTransferObjects;
using AuthenticationService.CQS.Commands.AccountCommands;
using AuthenticationService.CQS.Queries.AccountQueries;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Buisness.Services
{
    public class AccountService : IAccountService
    {
        private readonly IMediator mediator;
        private readonly IConfiguration configuration;

        public AccountService(IMediator mediator, IConfiguration configuration)
        {
            this.mediator = mediator;
            this.configuration = configuration;
        }

        public async Task<AccountDTO> GetAccountByEmailAsync(string email)
        {
            var dto = await mediator.Send(new GetAccountByEmailQuery()
            {
                Email = email
            });
            return dto;
        }

        public async Task<AccountDTO> GetAccountByIdAsync(int Id)
        {
            var dto = await mediator.Send(new GetAccountByIdQuery()
            {
                Id = Id
            });
            return dto;
        }

        public async Task<int> CreateAccountAsync(AccountDTO dto)
        {

            dto.Password = CreateMd5(dto.Password);

            int id = await mediator.Send(new AddAccountCommand()
            {
                accountDTO = dto
            });
            return id;
        }

        public async Task<int> RemoveAccountAsync(AccountDTO dto)
        {
             

            int res = await mediator.Send(new DeleteAccountCommand()
            {
                accountDTO = dto
            });
            return res;
        }

        public async Task<bool> CheckUserPassword(AccountDTO dto)
        {
            try
            {
                var dbAccount = await mediator.Send(new GetAccountByEmailQuery()
                {
                    Email = dto.Email
                });

                if (dbAccount != null && CreateMd5(dto.Password.Trim()).Equals(dbAccount.Password))
                {
                    return true;
                }
                else
                    return false;

            }
            catch (Exception)
            {
                throw;
            }
        }

        private string CreateMd5(string password)
        {
            try
            {
                var passwordSalt = configuration.GetSection("PasswordSalt");

                using MD5 md5 = MD5.Create();
                var inputBytes = System.Text.Encoding.UTF8.GetBytes(password + passwordSalt);
                var hashBytes = md5.ComputeHash(inputBytes);
                return Convert.ToHexString(hashBytes);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
