using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

using QDR_Server.Services.CRUD;
using QDR_Server.Services.Token;
using QDR_Server.Data.DTO;
using QDR_Server.Data.Response;
using FluentValidation;

namespace QDR_Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController(TokenService tokenService, UserService userService, IValidator<RegisterDTO> registerValid, IValidator<LoginDTO> loginValid) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult> RegisterUser([FromBody] RegisterDTO registerData)
        {
            var validResult = await registerValid.ValidateAsync(registerData);

            if (!validResult.IsValid) return BadRequest(validResult.ToErrorResponse());

            var userData = new CreateUserDTO
            {
                Username = registerData.Username,
                Email = registerData.Email,
                Password = registerData.Password,
            };

            var (user, result) = await userService.CreateUser(userData);

            if (result != UserOperationStatus.Success || user is null)
            {
                return result switch
                {
                    UserOperationStatus.EmailTaken => Conflict("Email already in use."),
                    _ => BadRequest()
                };
            }

            var token = tokenService.GenerateToken(user);
            return Ok(new { token });
        }

        [HttpPost("login")]
        public async Task<ActionResult> LoginUser([FromBody] LoginDTO loginData)
        {
            var validResult = await loginValid.ValidateAsync(loginData);

            if (!validResult.IsValid) return BadRequest(validResult.ToErrorResponse());

            var user = await userService.GetUserByEmailForAuth(loginData.Email);

            if (user is null || !BCrypt.Net.BCrypt.Verify(loginData.Password, user.PasswordHash))
                return Unauthorized("Invalid email or password.");

            var token = tokenService.GenerateToken(user);
            return Ok(new { token });
        }
    }
}