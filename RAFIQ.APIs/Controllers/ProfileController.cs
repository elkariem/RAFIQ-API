using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.APIs.DTOs;
using RAFIQ.APIs.Errors;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Profile;
using RAFIQ.Application.Services.Core;
using System.Security.Claims;

namespace RAFIQ.APIs.Controllers
{
    public class ProfileController : ApisControllerBase
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentProfileResponse>> GetProfile(int id)
        {
            var result = await _profileService.GetProfileAsync(id);

            if(!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("my-profile")]
        [Authorize(Roles = "Student,Instructor")]
        public async Task<ActionResult<StudentProfileResponse>> GetMyProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _profileService.GetMyProfileAsync(userId);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("profiles")]
        public async Task<ActionResult<PaginationResponse<StudentProfileResponse>>> GetAllProfiles([FromQuery] ProfileSpecParams specParams)
        {
            var result = await _profileService.GetAllProfileAsync(specParams);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

        [HttpPost("update-profile")]
        [Authorize(Roles = "Student")]
        public async Task<ActionResult<StudentProfileResponse>> UpdateProfile([FromForm] UpdateStudentProfileDTO model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var updateModel = new UpdateStudentProfileModel
            {
                UserId = userId,
                Headline = model.Headline,
                ProfilePictureSnapshot = model.ProfilePicture is not null ? new ProfilePictureSnapshot() { ProfilePicture = model.ProfilePicture.OpenReadStream(), Name = model.ProfilePicture.FileName, Length = model.ProfilePicture.Length } : null,
                DateOfBirth = model.DateOfBirth,
                City = model.City,
                Bio = model.Bio,
                LinkedInUrl = model.LinkedInUrl,
                TwitterUrl = model.TwitterUrl,
                FacebookUrl = model.FacebookUrl,
                InstagramUrl = model.InstagramUrl
            };

            var result = await _profileService.UpdateProfileAsync(updateModel);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);

        }

        [HttpGet("all-instructors")]
        public async Task<ActionResult<IEnumerable<InstructorResponse>>> GetAllInstructors()
        {
            var result = await _profileService.GetAllInstructorAsync();
            
            if(!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }
    }
}
