using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.Application.DTOs.Application;
using RAFIQ.Application.Services.Core;

namespace RAFIQ.APIs.Controllers
{
    public class JobRoleController : ApisControllerBase
    {
        private readonly IJobRoleService _jobRoleService;

        public JobRoleController(IJobRoleService jobRoleService)
        {
            _jobRoleService = jobRoleService;
        }

        [HttpGet("jobRoles")]
        public async Task<ActionResult<IEnumerable<JobRoleResponse>>> GetAllJobRoles()
        {
            var result = await _jobRoleService.GetAllJobRolesAsync();

            return Ok(result.Data);
        }
    }
}
