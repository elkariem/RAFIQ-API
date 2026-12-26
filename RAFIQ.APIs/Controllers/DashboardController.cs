using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.APIs.Errors;
using RAFIQ.Application.DTOs.Dashboards;
using RAFIQ.Application.DTOs.NewFolder;
using RAFIQ.Application.DTOs.Profiles;
using RAFIQ.Application.Services.Core;
using System.Security.Claims;

namespace RAFIQ.APIs.Controllers
{
    public class DashboardController : ApisControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AdminDashboard>> AdminDashboard()
        {
            var userId =  User.FindFirstValue(ClaimTypes.NameIdentifier);

            var dashboard = await _dashboardService.GetAdminDashboardAsync(userId);

            if (dashboard is null)
                return Unauthorized(new ApiResponse(401, "User account not found."));

            return Ok(dashboard);
        }

        [HttpGet("instructor")]
        [Authorize(Roles = "Instructor")]
        public async Task<ActionResult<InstructorDashboard>> InstructorDashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var dashboard = await _dashboardService.GetInstructorDashboardAsync(userId);

            if (dashboard is null)
                return Unauthorized(new ApiResponse(401, "User account not found."));

            return Ok(dashboard);
        }

        [HttpGet("student")]
        [Authorize(Roles = "Student,Instructor")]
        public async Task<ActionResult<StudentDashboard>> StudentDashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var dashboard = await _dashboardService.GetStudentDashboardAsync(userId);

            if (dashboard is null)
                return Unauthorized(new ApiResponse(401, "User account not found."));

            return Ok(dashboard);
        }
    }
}
