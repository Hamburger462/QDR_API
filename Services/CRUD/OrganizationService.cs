using Microsoft.EntityFrameworkCore;
using QDR_Server.Data;
using QDR_Server.Data.DTO;
using QDR_Server.Data.Models;
using QDR_Server.Data.Response;
using QDR_Server.Data.Service;
using QDR_Server.Services.OrgPermissions;

namespace QDR_Server.Services.CRUD
{
    public class OrganizationService(AppDbContext context)
    {
        // Get all organizations
        public async Task<(PagedResult<OrganizationDTO>?, OrgOperationStatus)> GetAllOrgs(string? cursorId, int size = 10)
        {
            var query = context.Organizations.AsQueryable();

            if (Guid.TryParse(cursorId, out var orgId))
            {
                if (cursorId != null)
                {
                    var cursor = await context.Organizations
                        .Where(o => o.Id == orgId)
                        .Select(o => new { o.Id, o.Name })
                        .FirstOrDefaultAsync();

                    if (cursor == null) return (null, OrgOperationStatus.OrganizationNotFound);

                    query = query.Where(o =>
                        string.Compare(o.Name, cursor.Name) > 0 ||
                        (o.Name == cursor.Name && o.Id.CompareTo(cursor.Id) > 0));
                }
            }

            var orgs = await query
                .OrderBy(o => o.Name)
                .ThenBy(o => o.Id)
                .Select(o => new OrganizationDTO
                {
                    Id = o.Id,
                    Name = o.Name,
                    Email = o.Email,
                    Description = o.Description,
                    isVerified = o.IsVerified,
                })
                .Take(size + 1)
                .ToListAsync();

            if (orgs.Count == 0) return (null, OrgOperationStatus.OrganizationNotFound);

            var hasMore = orgs.Count > size;
            if (hasMore) orgs.RemoveAt(orgs.Count - 1);

            return (new PagedResult<OrganizationDTO>(orgs, orgs.Last().Id, hasMore),
                    OrgOperationStatus.Success);
        }

        // Get single organization by id
        public async Task<(OrganizationDTO?, OrgOperationStatus)> GetOrgById(Guid id)
        {
            var org = await context.Organizations.Select(o =>
            new OrganizationDTO
            {
                Id = o.Id,
                Name = o.Name,
                Email = o.Email,
                Description = o.Description,
                isVerified = o.IsVerified,
            }).FirstOrDefaultAsync();
            if (org == null) return (null, OrgOperationStatus.OrganizationNotFound);
            return (org, OrgOperationStatus.Success);
        }
        // Get the organizations a user belongs to, with the user's position in each
        public async Task<List<UserOrganizationDTO>> GetUserOrgs(Guid userId)
        {
            return await context.UserOrganizations
                .Where(uo => uo.UserId == userId)
                .Join(context.Organizations,
                    uo => uo.OrganizationId,
                    o => o.Id,
                    (uo, o) => new UserOrganizationDTO
                    {
                        Id = o.Id,
                        Name = o.Name,
                        Email = o.Email,
                        Description = o.Description,
                        isVerified = o.IsVerified,
                        Position = uo.Position,
                    })
                .OrderBy(o => o.Name)
                .ThenBy(o => o.Id)
                .ToListAsync();
        }
        // Create an organization instance
        public async Task<OrgOperationStatus> CreateOrg(CreateOrgDTO dto)
        {
            var newOrg = new Organization
            {
                Name = dto.Name,
                Email = dto.Email,
                Description = dto.Description ?? "",
            };
            context.Organizations.Add(newOrg);
            await context.SaveChangesAsync();
            return OrgOperationStatus.Success;
        }
        // Update an organization instance by id
        public async Task<OrgOperationStatus> UpdateOrg(Guid id, UpdateOrgDTO dto, CurrentUserDTO currentUser)
        {
            var org = await context.Organizations.FirstOrDefaultAsync(o => o.Id == id);
            if (org == null) return OrgOperationStatus.OrganizationNotFound;

            if (Guid.TryParse(currentUser.Id, out var result))
            {
                var permStatus = await OrganizationPositionService.IsEnoughPerms(context, result, org.Id, OrganizationPermissions.EditEvent);
                if (permStatus != OperationStatus.Success) return OrgOperationStatus.Failure;
            }

            org.Name = dto.Name ?? org.Name;
            org.Email = dto.Email ?? org.Email;
            org.Description = dto.Description ?? org.Description;
            await context.SaveChangesAsync();
            return OrgOperationStatus.Success;
        }
        // Delete an organization instance by id
        public async Task<OrgOperationStatus> DeleteOrg(Guid id, CurrentUserDTO currentUser)
        {
            var org = await context.Organizations.FirstOrDefaultAsync(o => o.Id == id);
            if (org == null) return OrgOperationStatus.OrganizationNotFound;

            if (Guid.TryParse(currentUser.Id, out var result))
            {
                var permStatus = await OrganizationPositionService.IsEnoughPerms(context, result, org.Id, OrganizationPermissions.EditEvent);
                if (permStatus != OperationStatus.Success) return OrgOperationStatus.Failure;
            }

            context.Organizations.Remove(org);
            await context.SaveChangesAsync();
            return OrgOperationStatus.Success;
        }

        // Create a default user organization
        public Organization CreateDefaultOrg(string name, string email)
        {
            return new Organization
            {
                Name = $"{name}'s Organization",
                Email = email,
                Description = ""
            };
        }
    }
}