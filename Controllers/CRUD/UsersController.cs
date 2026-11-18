using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using QDR_Server.Data.DTO;
using QDR_Server.Data.Response;
using QDR_Server.Services.CRUD;
using QDR_Server.Services.Authorization;
using FluentValidation;

namespace QDR_Server.Controllers.CRUD
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(UserService userService, IValidator<CreateUserDTO> createValid, IValidator<UpdateUserDTO> updateValid) : ControllerBase
    {
        // GET: api/<UsersController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetAll(string? cursorId)
        {
            var (users, status) = await userService.GetAllUsers(cursorId);
            switch (status)
            {
                case UserOperationStatus.UserNotFound:
                    return Ok(new UserDTO[] { });
                case UserOperationStatus.Success:
                    return Ok(users);
                default:
                    return BadRequest();
            }
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>> GetById(Guid id)
        {
            var (user, status) = await userService.GetUserById(id);

            switch (status)
            {
                case UserOperationStatus.UserNotFound:
                    return NotFound();
                case UserOperationStatus.Success:
                    return Ok(user);
                default:
                    return BadRequest();
            }
        }

        // POST api/<UsersController>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserDTO>> Create([FromBody] CreateUserDTO dto)
        {
            var validResult = await createValid.ValidateAsync(dto);

            if (!validResult.IsValid) return BadRequest(validResult.ToErrorResponse());

            var (user, result) = await userService.CreateUser(dto);

            if (result != UserOperationStatus.Success || user is null)
            {
                return result switch
                {
                    UserOperationStatus.EmailTaken => Conflict("Email already in use."),
                    _ => BadRequest()
                };
            }

            var response = new UserDTO(
                user.Id,
                user.Username,
                user.Email,
                user.Role,
                user.IsVerified);

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, response);
        }

        // PUT api/<UsersController>/5
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserDTO dto)
        {
            var validResult = await updateValid.ValidateAsync(dto);

            if (!validResult.IsValid) return BadRequest(validResult.ToErrorResponse());

            var userCred = this.GetUserCred();
            if (userCred == null) return NotFound();

            var result = await userService.UpdateUser(id, dto, userCred);

            switch (result)
            {
                case UserOperationStatus.UserNotFound:
                    return NotFound();
                case UserOperationStatus.EmailTaken:
                    return BadRequest();
                case UserOperationStatus.Success:
                    return Ok();
                default:
                    return BadRequest();
            }
        }

        // DELETE api/<UsersController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userCred = this.GetUserCred();
            if (userCred == null) return NotFound();

            var status = await userService.DeleteUser(id, userCred);
            switch (status)
            {
                case UserOperationStatus.UserNotFound:
                    return NotFound();
                case UserOperationStatus.Success:
                    return Ok();
                default:
                    return BadRequest();
            }
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<UserDTO>> GetCurrentUser()
        {
            var userCred = this.GetUserCred();
            if (userCred == null) return NotFound();
            if (Guid.TryParse(userCred.Id, out var result))
            {
                var (user, status) = await userService.GetUserById(result);
                return Ok(user);
            }
            else return BadRequest();
        }
    }
}