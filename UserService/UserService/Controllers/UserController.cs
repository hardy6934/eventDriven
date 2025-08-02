using AutoMapper;
using MassTransit;
using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Mvc;
using Serilog;
using SharedModels.Contracts;
using UserService.Core.Abstractions;
using UserService.Core.DTOs;
using UserService.Models.RequestModels;

namespace UserService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {

        private readonly IUserService userService;
        private readonly IMapper mapper;
        private readonly IPublishEndpoint _publishEndpoint;
        public UserController(IUserService userService, IMapper mapper, IPublishEndpoint publishEndpoint)
        {
            this.userService = userService;
            this.mapper = mapper;
            _publishEndpoint = publishEndpoint;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserAsync(UserRequestModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }

                var res = await userService.CreateUserAsync(mapper.Map<UserDTO>(model)); 
                return res > 0 ?  Ok() : StatusCode(500);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}. {Environment.NewLine}  {ex.StackTrace}");
                return StatusCode(500);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetUserAsync()
        {
            try
            {

                var accountIdClaim = User.FindFirst("AccountId").Value;
                if (!int.TryParse(accountIdClaim, out int intAccountIdClaim))
                    return BadRequest("Token was invalid");

                var userDTO = await userService.GetUserByIdAsNoTrackingAsync(intAccountIdClaim);

                return Ok(userDTO);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}. {Environment.NewLine}  {ex.StackTrace}");
                return StatusCode(500);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Delete()
        {
            try
            {

                var accountIdClaim = User.FindFirst("AccountId").Value;
                if (!int.TryParse(accountIdClaim, out int intAccountIdClaim))
                    return BadRequest("Token was invalid");

                var userDTO = await userService.GetUserByIdAsNoTrackingAsync(intAccountIdClaim);
                if (userDTO is null)
                    return NotFound();

                var res = await userService.DeleteUserAsync(userDTO);

                if (res > 0)
                {
                    await _publishEndpoint.Publish(new UserDeleted(
                         Id: userDTO.Id,
                         Email: userDTO.Email,
                         FullName: userDTO.FullName,
                         Age: userDTO.Age,
                         AccountId: userDTO.AccountId
                    ));  
                    return Ok();
                }
                else {
                    return StatusCode(500, "something went wrong!");
                } 
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}. {Environment.NewLine}  {ex.StackTrace}");
                return StatusCode(500);
            }
        }
    }
}
