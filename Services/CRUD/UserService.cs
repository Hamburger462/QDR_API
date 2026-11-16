using Microsoft.EntityFrameworkCore;
using QDR_Server.Data;
using QDR_Server.Data.DTO;
using QDR_Server.Data.Models;
using QDR_Server.Data.Service;
using QDR_Server.Data.Response;

namespace QDR_Server.Services.CRUD
{
    public class UserService(AppDbContext context, OrganizationService organizationService)
    {
        public async Task<(PagedResult<UserDTO>?, UserOperationStatus)> GetAllUsers(string? cursorId, int size = 10)
        {
            var query = context.Users.AsQueryable();

            if (Guid.TryParse(cursorId, out var userId))
            {
                if (cursorId != null)
                {
                    var cursor = await context.Users
                        .Where(u => u.Id == userId)
                        .Select(u => new { u.Id, u.CreatedAt })
                        .FirstOrDefaultAsync();

                    if (cursor == null) return (null, UserOperationStatus.UserNotFound);

                    query = query.Where(u =>
                        u.CreatedAt < cursor.CreatedAt ||
                        (u.CreatedAt == cursor.CreatedAt && u.Id.CompareTo(cursor.Id) < 0));
                }
            }

            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .ThenByDescending(u => u.Id)
                .Select(u => new UserDTO(
                    u.Id,
                    u.Username,
                    u.Email,
                    u.Role,
                    u.IsVerified))
                .Take(size + 1)
                .ToListAsync();

            if (users.Count == 0) return (null, UserOperationStatus.UserNotFound);

            var hasMore = users.Count > size;
            if (hasMore) users.RemoveAt(users.Count - 1);

            return (new PagedResult<UserDTO>(users, users.Last().Id, hasMore),
                    UserOperationStatus.Success);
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

        public async Task<(User? User, UserOperationStatus)> CreateUser(CreateUserDTO dto)
        {
            var emailTaken = await context.Users.AnyAsync(u => u.Email == dto.Email);
            if (emailTaken)
                return (null, UserOperationStatus.EmailTaken);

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

            return (user, UserOperationStatus.Success);
        }

        public async Task<UserOperationStatus> UpdateUser(Guid id, UpdateUserDTO dto, CurrentUserDTO currentUser)
        {
            if (Guid.TryParse(currentUser.Id, out var authUserId))
            {
                if (authUserId != id) return UserOperationStatus.UserNotFound;
            }
            var user = await context.Users
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user is null)
                return UserOperationStatus.UserNotFound;

            if (dto.Username is not null)
                user.Username = dto.Username;

            if (dto.Email is not null)
            {
                var emailTaken = await context.Users.AnyAsync(u => u.Email == dto.Email && u.Id != id);
                if (emailTaken) return UserOperationStatus.EmailTaken;

                user.Email = dto.Email;
            }

            await context.SaveChangesAsync();
            return UserOperationStatus.Success;
        }

        public async Task<UserOperationStatus> DeleteUser(Guid id, CurrentUserDTO currentUser)
        {
            if(Guid.TryParse(currentUser.Id, out var authUserId))
            {
                if (authUserId != id) return UserOperationStatus.UserNotFound;
            }
            var user = await context.Users
                .Include(u => u.UserOrganizations)
                .ThenInclude(uo => uo.Organization)
                .ThenInclude(o => o!.UserOrganizations)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user is null) return UserOperationStatus.UserNotFound;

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