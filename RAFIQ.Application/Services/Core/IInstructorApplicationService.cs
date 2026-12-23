using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Instructor;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services.Core
{
    public interface IInstructorApplicationService
    {
        Task<ServiceResult<ApplicationResponse>> CreateInstructorApplicationAsync(InstructorApplicationModel application);
        Task<ServiceResult<ApplicationResponse>> AcceptanceInstructorApplicationAsync(int id, ApplicationStauts status);
        Task<ServiceResult<IEnumerable<ApplicationResponse>>> GetAllInstructorApplicationsAsync();
        Task<ServiceResult<ApplicationResponse>> GetInstructorApplicationAsync(int id);
        Task<ServiceResult<ApplicationResponse>> GetMyApplicationAsync(string instructorId);
        Task<ServiceResult<ApplicationResumeResponse>> GetInstructorApplicationResumeAsync(int applicationId);
        Task<ServiceResult<ApplicationResumeResponse>> GetMyResumeAsync(string instructorId);

    }
}
