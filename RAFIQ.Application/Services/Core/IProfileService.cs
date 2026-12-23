using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Profile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services.Core
{
    public interface IProfileService
    {
        Task<ServiceResult<PaginationResponse<StudentProfileResponse>>> GetAllProfileAsync(ProfileSpecParams specParams);
        Task<ServiceResult<IEnumerable<InstructorResponse>>> GetAllInstructorAsync();
        Task<ServiceResult<StudentProfileResponse>> GetMyProfileAsync(string userId);
        Task<ServiceResult<StudentProfileResponse>> GetProfileAsync(int id);
        Task CreateProfileAsync(CreateStudentProfileModel model);
        Task<ServiceResult<StudentProfileResponse>> UpdateProfileAsync(UpdateStudentProfileModel model);
    }
}
