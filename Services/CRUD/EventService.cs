using Microsoft.EntityFrameworkCore;

using QDR_Server.Data;
using QDR_Server.Data.DTO;
using QDR_Server.Data.Models;
using QDR_Server.Data.Response;
using QDR_Server.Data.Service;
using QDR_Server.Services.OrgPermissions;

namespace QDR_Server.Services.CRUD
{
    public class EventService(AppDbContext context)
    {
        public async Task<(PagedResult<EventDTO>?, EventOperationStatus)> GetAllEvents(CurrentUserDTO? currentUser, string? cursorId, int size = 10)
        {
            var query = context.Events.AsQueryable();

            if (Guid.TryParse(currentUser?.Id, out var userGuid))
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
            if (Guid.TryParse(cursorId, out var eventId))
            {
                if (cursorId != null)
                {
                    var cursor = await context.Events
                        .Where(e => e.Id == eventId)
                        .Select(e => new { e.Id, e.CreatedAt })
                        .FirstOrDefaultAsync();

                    if (cursor == null) return (null, EventOperationStatus.EventNotFound);

                    query = query.Where(e =>
                        e.CreatedAt < cursor.CreatedAt ||
                        (e.CreatedAt == cursor.CreatedAt && e.Id.CompareTo(cursor.Id) < 0));
                }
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

            if (events.Count == 0)
            {
                return (null, EventOperationStatus.EventNotFound);
            }

            return (new PagedResult<EventDTO>(events, events.Last().Id, hasMore),
                    EventOperationStatus.Success);
        }

        // Events of one organization. Members of the organization also see its members-only events.
        public async Task<(PagedResult<EventDTO>?, EventOperationStatus)> GetEventsByOrganization(Guid organizationId, CurrentUserDTO? currentUser, string? cursorId, int size = 10)
        {
            var orgExists = await context.Organizations.AnyAsync(o => o.Id == organizationId);
            if (!orgExists) return (null, EventOperationStatus.OrganizationNotFound);

            var query = context.Events.Where(e => e.OrganizationID == organizationId);

            var isMember = Guid.TryParse(currentUser?.Id, out var userGuid) &&
                await context.UserOrganizations.AnyAsync(uo => uo.UserId == userGuid && uo.OrganizationId == organizationId);

            if (!isMember)
            {
                query = query.Where(e => e.Visibility == VisibilityLevels.Public);
            }

            // cursor filter
            if (Guid.TryParse(cursorId, out var eventId))
            {
                var cursor = await context.Events
                    .Where(e => e.Id == eventId)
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

            if (events.Count == 0)
            {
                return (null, EventOperationStatus.EventNotFound);
            }

            return (new PagedResult<EventDTO>(events, events.Last().Id, hasMore),
                    EventOperationStatus.Success);
        }

        public async Task<(EventDTO?, EventOperationStatus)> GetEventById(Guid id, CurrentUserDTO? currentUser)
        {
            var ev = await context.Events
                .Where(e => e.Id == id)
                .Select(e => new
                {
                    e.Id,
                    e.Name,
                    e.Description,
                    e.Date,
                    e.Location,
                    e.CreatedAt,
                    e.Visibility,
                    e.OrganizationID,
                })
                .FirstOrDefaultAsync();

            if (ev == null) return (null, EventOperationStatus.EventNotFound);

            var result = new EventDTO
            {
                Id = ev.Id,
                Name = ev.Name,
                Description = ev.Description,
                Date = ev.Date,
                Location = ev.Location,
                CreatedAt = ev.CreatedAt,
            };

            // Public events are open to everyone
            if (ev.Visibility == VisibilityLevels.Public) return (result, EventOperationStatus.Success);

            // Anything else is only for members of the event's organization
            if (!Guid.TryParse(currentUser?.Id, out var userGuid)) return (null, EventOperationStatus.Failure);

            var isMember = await context.UserOrganizations
                .AnyAsync(uo => uo.UserId == userGuid && uo.OrganizationId == ev.OrganizationID);

            if (!isMember) return (null, EventOperationStatus.Failure);

            return (result, EventOperationStatus.Success);
        }

        public async Task<EventOperationStatus> CreateEvent(CreateEventDTO dto, CurrentUserDTO currentUser)
        {
            var orgExists = await context.Organizations.AnyAsync(o => o.Id == dto.OrganizationID);
            if (!orgExists) return EventOperationStatus.OrganizationNotFound;
            if (Guid.TryParse(currentUser.Id, out var result))
            {
                var permStatus = await OrganizationPositionService.IsEnoughPerms(context, result, dto.OrganizationID, OrganizationPermissions.CreateEvent);
                if (permStatus != OperationStatus.Success) return EventOperationStatus.Failure;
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

        public async Task<EventOperationStatus> UpdateEvent(Guid id, UpdateEventDTO dto, CurrentUserDTO currentUser)
        {
            var eventEntity = await context.Events.FindAsync(id);
            if (eventEntity is null)
                return EventOperationStatus.EventNotFound;

            if (Guid.TryParse(currentUser.Id, out var result))
            {
                var permStatus = await OrganizationPositionService.IsEnoughPerms(context, result, eventEntity.OrganizationID, OrganizationPermissions.EditEvent);
                if (permStatus != OperationStatus.Success) return EventOperationStatus.Failure;
            }

            eventEntity.Name = dto.Name ?? eventEntity.Name;
            eventEntity.Description = dto.Description ?? eventEntity.Description;
            eventEntity.Date = dto.Date ?? eventEntity.Date;
            eventEntity.Location = dto.Location ?? eventEntity.Location;

            await context.SaveChangesAsync();
            return EventOperationStatus.Success;
        }

        public async Task<EventOperationStatus> DeleteEvent(Guid id, CurrentUserDTO currentUser)
        {
            var eventObj = await context.Events.FindAsync(id);
            if (eventObj is null) return EventOperationStatus.EventNotFound;

            if (Guid.TryParse(currentUser.Id, out var result))
            {
                var permStatus = await OrganizationPositionService.IsEnoughPerms(context, result, eventObj.OrganizationID, OrganizationPermissions.DeleteEvent);
                if (permStatus != OperationStatus.Success) return EventOperationStatus.Failure;
            }

            context.Events.Remove(eventObj);
            await context.SaveChangesAsync();

            return EventOperationStatus.Success;
        }
    }
}