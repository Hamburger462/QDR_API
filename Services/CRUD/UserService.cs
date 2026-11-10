using Microsoft.EntityFrameworkCore;
using QDR_Server.Data;
using QDR_Server.Data.DTO;
using QDR_Server.Data.Models;

namespace QDR_Server.Services.CRUD
{
    // Status codes
    public enum UserOperationStatus
    {
        Success,
        UserNotFound,
        EmailTaken,
        OrganizationNotFound
    }

    public class UserService(AppDbContext context, OrganizationService organizationService)
    {
        public async Task<(IEnumerable<UserDTO>?, UserOperationStatus)> GetAllUsers()
        {
            var users = await context.Users
                .Select(user => new UserDTO(
                    user.Id,
                    user.Username,
                    user.Email,
                    user.Role,
                    user.IsVerified))
                .ToListAsync();
            if (users.Count == 0) return (null, UserOperationStatus.UserNotFound);
            return (users, UserOperationStatus.Success);
        }

        public async Task<(UserDTO?, UserOperationStatus)> GetUserById(Guid id)
        {
            var user = await context.Users
                .FirstOrDefaultAsync(u => u.Id == id);

            if(user == null) return (null, UserOperationStatus.UserNotFound) ;

            return (
                new UserDTO(
                user.Id,
                user.Username,
                user.Email,
                user.Role,
                user.IsVerified), UserOperationStatus.Success);
        }

        public async Task<User?> GetUserByEmailForAuth(string email)
        {
            return await context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<(UserOperationStatus, User? User)> CreateUser(CreateUserDTO dto)
        {
            var emailTaken = await context.Users.AnyAsync(u => u.Email == dto.Email);
            if (emailTaken)
                return (UserOperationStatus.EmailTaken, null);

            var org = organizationService.CreateDefaultOrg(dto.Username, dto.Email);

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Role = "Member",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            var userOrganization = new UserOrganization
            {
                User = user,
                Organization = org,
                Position = OrganizationPosition.Owner,
            };

            user.UserOrganizations.Add(userOrganization);
            context.Users.Add(user);
            await context.SaveChangesAsync();

            return (UserOperationStatus.Success, user);
        }

        public async Task<UserOperationStatus> UpdateUser(Guid id, UpdateUserDTO dto)
        {
            var user = await context.Users
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user is null)
                return UserOperationStatus.UserNotFound;

            if (dto.Username is not null)
                user.Username = dto.Username;

            if (dto.Email is not null)
            {
                var emailTaken = await context.Users.AnyAsync(u => u.Email == dto.Email && u.Id != id);
                if (emailTaken)
                    return UserOperationStatus.EmailTaken;

                user.Email = dto.Email;
            }

            await context.SaveChangesAsync();
            return UserOperationStatus.Success;
        }

        public async Task<UserOperationStatus> DeleteUser(Guid id)
        {
            var user = await context.Users
                .Include(u => u.UserOrganizations)
                .ThenInclude(uo => uo.Organization)
                .ThenInclude(o => o!.UserOrganizations)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user is null)
            return UserOperationStatus.UserNotFound;

            var orgsToDelete = user.UserOrganizations
                .Where(uo => uo.Position == OrganizationPosition.Owner)
                .Select(uo => uo.Organization!)
                .Where(org => org.UserOrganizations.Count == 1)
                .ToList();

            context.Organizations.RemoveRange(orgsToDelete);
            context.Users.Remove(user);

            await context.SaveChangesAsync();

            return UserOperationStatus.Success;
        }
    }
}