using AuthenticationService.Core.Abstractions;
using AuthenticationService.Core.DataTransferObjects;
using AuthenticationService.Core.Enums; 
using AuthenticationService.Models.RequestModels;
using AutoMapper;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using SharedModels.Contracts;

namespace AuthenticationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : Controller
    {
        private readonly IMapper mapper;
        private readonly IAccountService accountService;
        private readonly IRoleService roleService;
        private readonly IPublishEndpoint _publishEndpoint;
         
        public AccountController(IMapper mapper, IAccountService accountService, IRoleService roleService, IPublishEndpoint publishEndpoint)
        {
            this.mapper = mapper;
            this.accountService = accountService;
            this.roleService = roleService;
            _publishEndpoint = publishEndpoint;
        }

        /// <summary>
        /// Register an account
        /// </summary>
        /// <returns>OK</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Nullable), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Nullable), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Nullable), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Nullable), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RegisterAccountAsync([FromBody] RegistrationRequestModel request)
        { 

            if (await accountService.GetAccountByEmailAsync(request.Email) != null)
            {
                return StatusCode(409, "This email is busy");
            }

            var roleDTO = await roleService.GetRoleByRoleName(Enums.Roles.User.ToString());
            
            if (roleDTO is null) 
                return StatusCode(500, "Something went wrong (roles)");

            var accountDTO = mapper.Map<AccountDTO>(request);
            accountDTO.RoleId = roleDTO.Id;

            var resOfCreationId = await accountService.CreateAccountAsync(accountDTO);

            if (resOfCreationId != 0)
            {
                await _publishEndpoint.Publish(new AccountRegistered(
                     AccountId: resOfCreationId,
                     Email: accountDTO.Email, 
                     RegisteredAtUtc: DateTime.UtcNow
                 ));

                return Ok("Successfully registred");
            }
            else {
                return StatusCode(500, "something went wrong!");
            }
             
              
        } 


    }
}
