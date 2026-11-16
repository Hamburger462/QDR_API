using Microsoft.AspNetCore.Mvc;

using QDR_Server.Data.DTO;
using QDR_Server.Data.Response;
using QDR_Server.Services.Authorization;
using QDR_Server.Services.CRUD;

namespace QDR_Server.Controllers.CRUD{
    [Route("api/[controller]")]
    [ApiController]
    public class OrgsController(OrganizationService orgService) : ControllerBase
    {
        // GET: api/<OrgsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrganizationDTO>>> GetAll(string? cursorId)
        {
            var (orgs, status) = await orgService.GetAllOrgs(cursorId);
            switch (status)
            {
                case OrgOperationStatus.OrganizationNotFound:
                    return Ok(new OrganizationDTO[] { });
                case OrgOperationStatus.Success:
                    return Ok(orgs);
                default:
                    return BadRequest();
            }
        }

        // GET api/<OrgsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>> GetById(Guid id)
        {
            var (org, status) = await orgService.GetOrgById(id);

            switch (status) {
                case OrgOperationStatus.OrganizationNotFound:
                    return NotFound();
                case OrgOperationStatus.Success:
                    return Ok(org);
                default:
                    return BadRequest();
            }
        }

        // POST api/<OrgsController>
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateOrgDTO dto)
        {
            var status = await orgService.CreateOrg(dto);
            switch (status)
            {
                case OrgOperationStatus.Failure:
                    return BadRequest();
                case OrgOperationStatus.Success:
                    return Ok();
                default:
                    return BadRequest();
            }
        }

        // PUT api/<OrgsController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateOrgDTO dto)
        {
            var user = this.GetUserCred();
            if (user == null) return Unauthorized();

            var status = await orgService.UpdateOrg(id, dto, user);

            switch (status)
            {
                case OrgOperationStatus.OrganizationNotFound:
                    return NotFound();
                case OrgOperationStatus.Success:
                    return Ok();
                default:
                    return BadRequest();
            }
        }

        // DELETE api/<OrgsController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = this.GetUserCred();
            if (user == null) return Unauthorized();

            var status = await orgService.DeleteOrg(id, user);

            switch (status) {
                case OrgOperationStatus.Success:
                    return Ok();
                default:
                    return BadRequest();
            }
        }
    }
}