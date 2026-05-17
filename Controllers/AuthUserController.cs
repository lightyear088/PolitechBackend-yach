using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using PolitechBackend.Data;
using PolitechBackend.Models.Enitities;
using PolitechBackend.Services;
using PolitechBackend.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Tracker.TelegramBot.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthUserController : ControllerBase
    {
        private readonly IAuthUserService _authUserService;

        public AuthUserController(IAuthUserService authUserService )
        {
            _authUserService = authUserService;
        }

        [HttpPost]
        [Route("registeruser")]
        public async Task<ActionResult> RegisterUser(UserDataDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest("Invalid");
            }

            var userData = new UserData
            {
                TelegramId = dto.TelegramId,
                EmailAddress = dto.EmailAddress,
                Name = dto.Name,
                LastName = dto.LastName,
                Patronymic = dto.Patronymic,
                Member = dto.Member,
                UniversityGroupId = dto.UniversityGroupId
            };

            var createdUser = await _authUserService.RegisterUserAndReturn(userData);

            if (createdUser == null)
                return BadRequest(new { status = "Error", message = "Could not create user" });

            return Ok(createdUser);
        }

        [HttpPost]
        [Route("sendverificationcode")]
        public async Task<ActionResult> SendVerificationCode([FromQuery]  AuthorizationMethods authorizationMethod, [FromQuery] string address)
        {
            AuthResult result = await _authUserService.SendVerificationCode(authorizationMethod, address);

            return result switch
            {
                AuthResult.Success => Ok(new { status = "Success", message = "Verification code sent successfully" }),
                AuthResult.InvalidEmail => BadRequest(new { status = "Invalid", message = "Invalid email address or email does not exist" }),
                AuthResult.TelegramUserNotFound => BadRequest(new { status = "Invalid", message = "User has not started chat with the bot yet" }),
                _ => StatusCode(500, new { status = "error", message = "Internal server error" })
            };
        }

        [HttpPost]
        [Route("checkverificationcode")]
        public async Task<ActionResult> CheckVerificationCode(AuthorizationMethods authorizationMethod, string address, string code)
        {
            AuthResult result = await _authUserService.CheckVerificationCode(address, code);

            switch (result)
            {
                case AuthResult.Success:
                    bool isRegistered = await _authUserService.IsUserRegistration(authorizationMethod, address);

                    if (isRegistered)
                    {
                        return Ok(new
                        {
                            status = "Success",
                            message = "Verification successful. User is registered."
                        });
                    }
                    else
                    {
                        return Ok(new
                        {
                            status = "Need_registration",
                            message = "Verification successful, but user is not registered."
                        });
                    }

                case AuthResult.InvalidCode:
                    return BadRequest(new { status = "Invalid", message = "Invalid verification code." });

                case AuthResult.CodeExpired:
                    return BadRequest(new { status = "Error", message = "Verification code has expired." });

                default:
                    return StatusCode(500, new { status = "Error", message = "Internal server error." });
            }
        }

        [HttpGet]
        [Route("getuserdata")]
        public async Task<UserData?> GetUserData(AuthorizationMethods authorizationMethod, string address)
        {
            return await _authUserService.GetUserData(authorizationMethod, address);
        }

        [HttpGet]
        [Route("getdatauniversity")]
        public async Task<List<UniversityGroupsModel>> GetDataUniversity()
        {
            return await _authUserService.GetDataUniversity();
        }

        [HttpPost]
        [Route("checkregistration")]
        public async Task CheckRegistration(long telegramId)
        {

            Console.WriteLine(1);
        }

        [HttpGet]
        [Route("checkauthbytelegram")]
        public async Task<ActionResult> CheckAuthByTelegram(long telegramId)
        {
            bool isAuthorized = await _authUserService.CheckAuthorizationByTelegramId(telegramId);

            if (isAuthorized)
            {
                return Ok(new
                {
                    status = "Registered",
                    message = "User is Registered."
                });
            }
            else
            {
                return Unauthorized(new
                {
                    status = "Need_registration",
                    message = "User is not Registered."
                });
            }
        }

        [HttpPost]
        [Route("login")]
        public async Task<ActionResult> Login([FromBody] LoginRequestDTO request)
        {
            var user = await _authUserService.GetUserData(request.Method, request.Address);

            if (user == null)
            {
                return Unauthorized(new { status = "Error", message = "User not found." });
            }

            string tokenString = _authUserService.GenerateJwtToken(user);

            return Ok(new
            {
                token = tokenString,
                user = user
            });
        }

        public class LoginRequestDTO
        {
            public AuthorizationMethods Method { get; set; }
            public string Address { get; set; }
        }

    }

}
