using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QDR_Server.Data.DTO;
using QDR_Server.Data.Response;
using QDR_Server.Data.Service;
using QDR_Server.Services.Authorization;
using QDR_Server.Services.CRUD;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace QDR_Server.Controllers.CRUD
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController(EventService eventService, IValidator<CreateEventDTO> createValid, IValidator<UpdateEventDTO> updateValid) : ControllerBase
    {
        // GET: api/<EventsController>
        [HttpGet]
        public async Task<ActionResult<List<EventDTO>>> GetAll(string? cursorId)
        {
            var userCred = this.GetUserCred();

            var (events, status) = await eventService.GetAllEvents(userCred, cursorId);
            switch (status)
            {
                case EventOperationStatus.EventNotFound:
                    return Ok(new EventDTO[] { });
                case EventOperationStatus.Success:
                    return Ok(events);
                default:
                    return BadRequest();
            }
        }

        // GET api/<EventsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EventDTO>> GetById(Guid id)
        {
            var userCred = this.GetUserCred();

            var (events, status) = await eventService.GetEventById(id, userCred);
            switch (status)
            {
                case EventOperationStatus.EventNotFound:
                    return NotFound(new ResponseMessage("Event not found"));
                case EventOperationStatus.Failure:
                    return Unauthorized(new ResponseMessage("Only members of the organization can view this event"));
                case EventOperationStatus.Success:
                    return Ok(events);
                default:
                    return BadRequest();
            }
        }

        // GET api/<EventsController>/organization/5
        [HttpGet("organization/{organizationId}")]
        public async Task<ActionResult<PagedResult<EventDTO>>> GetByOrganization(Guid organizationId, string? cursorId, int size = 20)
        {
            size = Math.Clamp(size, 1, 50);

            var userCred = this.GetUserCred();

            var (events, status) = await eventService.GetEventsByOrganization(organizationId, userCred, cursorId, size);
            switch (status)
            {
                case EventOperationStatus.OrganizationNotFound:
                    return NotFound(new ResponseMessage("Organization not found"));
                case EventOperationStatus.EventNotFound:
                    return Ok(new EventDTO[] { });
                case EventOperationStatus.Success:
                    return Ok(events);
                default:
                    return BadRequest();
            }
        }

        // POST api/<EventsController>
        [Authorize]
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateEventDTO dto)
        {
            var validResult = await createValid.ValidateAsync(dto);

            if (!validResult.IsValid) return BadRequest(validResult.ToErrorResponse());

            var userCred = this.GetUserCred();
            if (userCred == null)
            {
                return NotFound();
            }

            var status = await eventService.CreateEvent(dto, userCred);
            switch (status)
            {
                case EventOperationStatus.OrganizationNotFound:
                    return BadRequest(new ResponseMessage("Event belongs to the invalid organization"));
                case EventOperationStatus.Success:
                    return Ok(new ResponseMessage("Event created successfully"));
                default:
                    return BadRequest();
            }
        }

        // PUT api/<EventsController>/5
        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] UpdateEventDTO dto)
        {
            var validResult = await updateValid.ValidateAsync(dto);

            if (!validResult.IsValid) return BadRequest(validResult.ToErrorResponse());

            var userCred = this.GetUserCred();
            if (userCred == null) return NotFound();

            var status = await eventService.UpdateEvent(id, dto, userCred);

            switch (status)
            {
                case EventOperationStatus.OrganizationNotFound:
                    return BadRequest(new ResponseMessage("Event belongs to the invalid organization"));
                case EventOperationStatus.Success:
                    return Ok(new ResponseMessage("Event updated successfully"));
                default:
                    return BadRequest();
            }
        }

        // DELETE api/<EventsController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var userCred = this.GetUserCred();
            if (userCred == null) return NotFound();

            var status = await eventService.DeleteEvent(id, userCred);
            switch (status)
            {
                case EventOperationStatus.EventNotFound:
                    return BadRequest(new ResponseMessage("Event does not exist"));
                case EventOperationStatus.Success:
                    return Ok(new ResponseMessage("Event has been deleted successfully"));
                default:
                    return BadRequest();
            }
        }
    }
}