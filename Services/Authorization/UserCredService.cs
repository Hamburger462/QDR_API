using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;

using Microsoft.AspNetCore.Mvc;
using QDR_Server.Data.DTO;

namespace QDR_Server.Services.Authorization
{
    public static class UserCredService
    {
        public static CurrentUserDTO? GetUserCred(this ControllerBase controller)
        {
            var id = controller.User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            var email = controller.User.FindFirstValue(JwtRegisteredClaimNames.Email);
            var role = controller.User.FindFirstValue(ClaimTypes.Role);

            if (id == null || email == null || role == null) return null;
            return new CurrentUserDTO() {
                Id = id,
                Email = email,
                Role = role
            };
        }
    }
}
