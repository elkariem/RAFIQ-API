using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.APIs.DTOs;
using RAFIQ.APIs.Errors;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Instructor;
using RAFIQ.Application.Services.Core;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Services;
using System.Security.Claims;

namespace RAFIQ.APIs.Controllers
{
    public class InstructorApplicationController : ApisControllerBase
    {
        private readonly IInstructorApplicationService _applicationService;

        public InstructorApplicationController(IInstructorApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpPost("apply")]
        [Authorize]
        public async Task<ActionResult<string>> Apply([FromForm] InstructorApplicationDTO application)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var newApp = new InstructorApplicationModel()
            {
                UserId = userId,
                ResumeSnapshot = new ResumeSnapshot() { Resume = application.Resume.OpenReadStream(), Name = application.Resume.FileName, Length = application.Resume.Length },
                WorkPreference = application.WorkPreference,
                JobRoleId = application.JobRoleId,
            };

            var result = await _applicationService.CreateInstructorApplicationAsync(newApp);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));


            return Ok(result.Message);
        }

        [HttpPost("acceptance")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<string>> AcceptanceApplication([FromForm] AcceptanceApplicationDTO application)
        {
            var result = await _applicationService.AcceptanceInstructorApplicationAsync(application.Id, application.ApplicationStauts);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Message);
        }

        [HttpGet("applications")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<ApplicationResponse>>> GetAllInstructorApplications()
        {
            var result = await _applicationService.GetAllInstructorApplicationsAsync();

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApplicationResponse>> GetInstructorApplication(int id)
        {
            var result = await _applicationService.GetInstructorApplicationAsync(id);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("my-application")]
        [Authorize(Roles = "Instructor")]
        public async Task<ActionResult<ApplicationResponse>> GetMyApplication()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _applicationService.GetMyApplicationAsync(userId);

            return Ok(result.Data);
        }

        [HttpGet("{applicationId:int}/resume")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> GetResume(int applicationId)
        {
            var result = await _applicationService.GetInstructorApplicationResumeAsync(applicationId);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return File(result.Data.Resume, result.Data.ContentType, "resume.pdf");
        }

        [HttpGet("resume/my-resume")]
        [Authorize(Roles = "Instructor")]
        public async Task<ActionResult> GetMyResume()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _applicationService.GetMyResumeAsync(userId);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return File(result.Data.Resume, result.Data.ContentType, "resume.pdf");
        }

    }
}
