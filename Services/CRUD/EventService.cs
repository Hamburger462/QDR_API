using Microsoft.EntityFrameworkCore;
using QDR_Server.Data;
using QDR_Server.Data.DTO;
using QDR_Server.Data.Models;
using QDR_Server.Data.Service;
using QDR_Server.Services.OrgPermissions;

namespace QDR_Server.Services.CRUD
{
    public enum EventOperationStatus
    {
        Success,
        EventNotFound,
        UserNotFound,
        OrganizationNotFound,
        CreationFailed,
        NotEnoughPermissions,
    }
    public class EventService(AppDbContext context)
    {
        public async Task<(PagedResult<EventDTO>?, EventOperationStatus)> GetAllEvents(string? userId, Guid? cursorId, int size = 10)
        {
            var query = context.Events.AsQueryable();

            if (Guid.TryParse(userId, out var userGuid))
            {
                query = query.Where(e =>
                    e.Visibility == VisibilityLevels.Public ||
                    (e.Visibility == VisibilityLevels.MembersOnly &&
                     context.UserOrganizations.Any(uo =>
                         uo.UserId == userGuid && uo.OrganizationId == e.OrganizationID)));
            }
            else
            {
                query = query.Where(e => e.Visibility == VisibilityLevels.Public);
            }

            // cursor filter
            if (cursorId != null)
            {
                var cursor = await context.Events
                    .Where(e => e.Id == cursorId)
                    .Select(e => new { e.Id, e.CreatedAt })
                    .FirstOrDefaultAsync();

                if (cursor == null) return (null, EventOperationStatus.EventNotFound);

                query = query.Where(e =>
                    e.CreatedAt < cursor.CreatedAt ||
                    (e.CreatedAt == cursor.CreatedAt && e.Id.CompareTo(cursor.Id) < 0));
            }

            var events = await query
                .OrderByDescending(e => e.CreatedAt)
                .ThenByDescending(e => e.Id)
                .Select(e => new EventDTO
                {
                    Id = e.Id,
                    Name = e.Name,
                    Description = e.Description,
                    Date = e.Date,
                    Location = e.Location,
                    CreatedAt = e.CreatedAt,
                })
                .Take(size + 1)
                .ToListAsync();

            var hasMore = events.Count > size;
            if (hasMore) events.RemoveAt(events.Count - 1);

            if(events.Count == 0)
            {
                return (null, EventOperationStatus.EventNotFound);
            }

            return (new PagedResult<EventDTO>(events, events.Last().Id, hasMore),
                    EventOperationStatus.Success);
        }

        public async Task<(EventDTO?, EventOperationStatus)> GetEventById(Guid id, string? userId)
        {
            var query = context.Events.Where(e => e.Id == id).AsQueryable();

            if(Guid.TryParse(userId, out var userGuid))
            {
                query = query.Where(e => e.Visibility == VisibilityLevels.Public || 
                (e.Visibility == VisibilityLevels.MembersOnly &&
                context.UserOrganizations.Any(uo => uo.UserId == userGuid && uo.OrganizationId == id)));
            }
                
            var result = await query.Select(e => new EventDTO
                {
                    Name = e.Name,
                    Description = e.Description,
                    Date = e.Date,
                    Location = e.Location,
                    CreatedAt = e.CreatedAt,
                }).FirstOrDefaultAsync();
            if (result == null) {
                return (null, EventOperationStatus.EventNotFound);
            }
            return (result, EventOperationStatus.Success);
        }

        public async Task<EventOperationStatus> CreateEvent(CreateEventDTO dto, string userID)
        {
            var orgExists = await context.Organizations.AnyAsync(o => o.Id == dto.OrganizationID);
            if (!orgExists) return EventOperationStatus.OrganizationNotFound;
            if (Guid.TryParse(userID, out var result))
            {
                var permStatus = await IsEnoughPerms(result, dto.OrganizationID, OrganizationPermissions.CreateEvent);
                if (permStatus != EventOperationStatus.Success) return permStatus;
            }
            

            var newEvent = new Event
            {
                Name = dto.Name,
                Description = dto.Description ?? string.Empty,
                Date = dto.Date,
                Location = dto.Location,
                OrganizationID = dto.OrganizationID
            };

            context.Events.Add(newEvent);
            await context.SaveChangesAsync();

            return EventOperationStatus.Success;
        }

        public async Task<EventOperationStatus> UpdateEvent(Guid id, UpdateEventDTO dto, string userId)
        {
            var eventEntity = await context.Events.FindAsync(id);
            if (eventEntity is null)
                return EventOperationStatus.EventNotFound;

            if (Guid.TryParse(userId, out var result))
            {
                var permStatus = await IsEnoughPerms(result, eventEntity.OrganizationID, OrganizationPermissions.EditEvent);
                if (permStatus != EventOperationStatus.Success) return permStatus;
            }

            eventEntity.Name = dto.Name ?? eventEntity.Name;
            eventEntity.Description = dto.Description ?? eventEntity.Description;
            eventEntity.Date = dto.Date ?? eventEntity.Date;
            eventEntity.Location = dto.Location ?? eventEntity.Location;

            await context.SaveChangesAsync();
            return EventOperationStatus.Success;
        }

        public async Task<EventOperationStatus> DeleteEvent(Guid id, string userId)
        {
            var eventObj = await context.Events.FindAsync(id);
            if (eventObj is null) return EventOperationStatus.EventNotFound;

            if (Guid.TryParse(userId, out var result))
            {
                var permStatus = await IsEnoughPerms(result, eventObj.OrganizationID, OrganizationPermissions.DeleteEvent);
                if (permStatus != EventOperationStatus.Success) return permStatus;
            }

            context.Events.Remove(eventObj);
            await context.SaveChangesAsync();

            return EventOperationStatus.Success;
        }

        private async Task<EventOperationStatus> IsEnoughPerms(Guid userId, Guid organizationId, string action)
        {
            var userPosition = await context.UserOrganizations.FirstOrDefaultAsync(uo => uo.UserId == userId && uo.OrganizationId == organizationId);
            if (userPosition == null)
            {
                return EventOperationStatus.UserNotFound;
            }
            if (!OrganizationPositionService.Has(userPosition.Position, action))
            {
                return EventOperationStatus.NotEnoughPermissions;
            }

            return EventOperationStatus.Success;
        }
    }
}
