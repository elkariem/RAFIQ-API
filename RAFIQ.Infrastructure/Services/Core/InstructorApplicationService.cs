using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Instructor;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Application.Persistence.Specifications.InstructorApplicationSpecs;
using RAFIQ.Application.Persistence.Specifications.Profile;
using RAFIQ.Application.Services.Core;
using RAFIQ.Application.Services.Storage;
using RAFIQ.Domain.Entities.InstructorModule;
using RAFIQ.Domain.Entities.StudentModule;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Identity;

namespace RAFIQ.Infrastructure.Services.Core
{
    public class InstructorApplicationService : IInstructorApplicationService
    {
        private readonly IUnitOfWork _rafiqUnitOfWork;
        private readonly IFileStorageService _fileStorageService;
        private readonly IValidator<ResumeSnapshot> _resumeValidator;
        private readonly ILogger<InstructorApplicationService> _logger;
        private readonly IMapper _mapper;
        private readonly IProfileService _profileService;
        private readonly UserManager<AppUser> _userManager;

        public InstructorApplicationService(IUnitOfWork rafiqUnitOfWork, IFileStorageService fileStorageService, IValidator<ResumeSnapshot> resumeValidator, ILogger<InstructorApplicationService> logger, UserManager<AppUser> userManager, IMapper mapper, IProfileService profileService)
        {
            _rafiqUnitOfWork = rafiqUnitOfWork;
            _fileStorageService = fileStorageService;
            _resumeValidator = resumeValidator;
            _logger = logger;
            _mapper = mapper;
            _profileService = profileService;
            _userManager = userManager;
        }

        public async Task<ServiceResult<ApplicationResponse>> CreateInstructorApplicationAsync(InstructorApplicationModel application)
        {
            var spec = new InstructorApplicationSpecifications(application.UserId);

            var existingApplication = await _rafiqUnitOfWork.Repository<InstructorApplication>().GetByIdWithSpecAsync(spec);

            if (existingApplication is not null)
                return new ServiceResult<ApplicationResponse>() { Succeeded = false, Message = "It's Not Allow To Apply Twice." };

            var validatorResult = await _resumeValidator.ValidateAsync(application.ResumeSnapshot);

            if (!validatorResult.IsValid)
                throw new ValidationException(validatorResult.Errors);

            var realJobRole = await _rafiqUnitOfWork.Repository<JobRole>().GetByIdAsync(application.JobRoleId);

            if (realJobRole is null || !realJobRole.IsActive)
                return new ServiceResult<ApplicationResponse>() { Succeeded = false, Message = "Selected Job Role is not available." };

            string? storageKey = null;

            try
            {
                storageKey = await _fileStorageService.UploadAsync(application.ResumeSnapshot.Resume, "Resumes", application.ResumeSnapshot.Name, StorageType.Private);

                var newApp = new InstructorApplication()
                {
                    UserId = application.UserId,
                    ResumeStorageKey = storageKey,
                    WorkPreference = application.WorkPreference,
                    JobRoleId = application.JobRoleId
                };

                await _rafiqUnitOfWork.Repository<InstructorApplication>().AddAsync(newApp);

                await _rafiqUnitOfWork.CompleteAsync();

                return new ServiceResult<ApplicationResponse>() { Succeeded = true, Message = "Application submitted successfully." };
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Failed to create Instructor Application for User {UserId}", application.UserId);

                if(storageKey is not null)
                {
                    try
                    {
                        await _fileStorageService.DeleteAsync(storageKey, "Resumes", StorageType.Private);
                    }
                    catch (Exception cleanUpEx)
                    {
                        _logger.LogError(cleanUpEx, "Failed to delete Resume. StorageKey: {storageKey}", storageKey);
                    }
                }
                return new ServiceResult<ApplicationResponse>() { Succeeded = false, Message = "Application creation failed." };
            }
        }

        public async Task<ServiceResult<ApplicationResponse>> AcceptanceInstructorApplicationAsync(int id, ApplicationStauts status)
        {
            var application = await _rafiqUnitOfWork.Repository<InstructorApplication>().GetByIdAsync(id);

            if (application is null)
                return new ServiceResult<ApplicationResponse>() { Succeeded = false, Message = "Applictaion is not found!" };
             
            if(status != ApplicationStauts.Approved && status != ApplicationStauts.Rejected)
                return new ServiceResult<ApplicationResponse>() { Succeeded = false , Message = "Invalid Application Value!" };

            if(application.ApplicationStauts == status)
                return new ServiceResult<ApplicationResponse>() { Succeeded = false, Message = "Application is already processed!" };

            application.ApplicationStauts = status;

            var instructor = await _userManager.FindByIdAsync(application.UserId);

            var profileSpec = new StudentProfileSpecification(application.UserId);

            var profile = await _rafiqUnitOfWork.Repository<Domain.Entities.StudentModule.StudentProfile>().GetByIdWithSpecAsync(profileSpec);

            if (status == ApplicationStauts.Approved)
            {
                await _userManager.AddToRoleAsync(instructor, "Instructor");

                if (application.WorkPreference == WorkPreference.Onsite)
                    profile.Role = "Instructor:Onsite";
                else
                    profile.Role = "Instructor:Remote";
            }
            else if (status == ApplicationStauts.Rejected)
            {
                if (await _userManager.IsInRoleAsync(instructor, "Instructor"))
                {
                    await _userManager.RemoveFromRoleAsync(instructor, "Instructor");
                    profile.Role = "Student";
                }
            }

            await _rafiqUnitOfWork.CompleteAsync();

            return new ServiceResult<ApplicationResponse>() { Succeeded = true, Message = (status == ApplicationStauts.Approved) ? "Application Accept Successfully." : "Application Rejected" };
        }

        public async Task<ServiceResult<IEnumerable<ApplicationResponse>>> GetAllInstructorApplicationsAsync() 
        {
            var spec = new InstructorApplicationSpecifications();

            var applications = await _rafiqUnitOfWork.Repository<InstructorApplication>().GetAllWithSpecAsync(spec);

            if (!applications.Any())
                return new ServiceResult<IEnumerable<ApplicationResponse>>() { Succeeded = false, Message = "Applications is not found!" };

            return new ServiceResult<IEnumerable<ApplicationResponse>>() { Succeeded = true, Data = _mapper.Map<IEnumerable<InstructorApplication>, IEnumerable<ApplicationResponse>>(applications) };
        }

        public async Task<ServiceResult<ApplicationResponse>> GetInstructorApplicationAsync(int id) 
        {
            var spec = new InstructorApplicationSpecifications(id);

            var application = await _rafiqUnitOfWork.Repository<InstructorApplication>().GetByIdWithSpecAsync(spec);

            if (application is null)
                return new ServiceResult<ApplicationResponse>() { Succeeded = false, Message = "Application is not found!" };

            return new ServiceResult<ApplicationResponse>() { Succeeded = true, Data = _mapper.Map<InstructorApplication, ApplicationResponse>(application)};
        }

        public async Task<ServiceResult<ApplicationResponse>> GetMyApplicationAsync(string instructorId)
        {
            var spec = new InstructorApplicationSpecifications(instructorId);

            var application = await _rafiqUnitOfWork.Repository<InstructorApplication>().GetByIdWithSpecAsync(spec);

            return new ServiceResult<ApplicationResponse>() { Succeeded = true, Data = _mapper.Map<InstructorApplication, ApplicationResponse>(application) };
        }

        public async Task<ServiceResult<ApplicationResumeResponse>> GetInstructorApplicationResumeAsync(int applicationId)
        {
            var application = await _rafiqUnitOfWork.Repository<InstructorApplication>().GetByIdAsync(applicationId);

            if (application is null)
                return new ServiceResult<ApplicationResumeResponse>() { Succeeded = false, Message = "Application is not found!" };

            var storageKey = application.ResumeStorageKey;
            
            var resume = await _fileStorageService.GetFileAsync(storageKey,"Resumes", StorageType.Private);

            if(resume is null)
                return new ServiceResult<ApplicationResumeResponse>() { Succeeded = false, Message = "Resume is not found!" };

            return new ServiceResult<ApplicationResumeResponse>() { Succeeded = true, Data = new ApplicationResumeResponse() { Resume = resume, ContentType = "application/pdf" } };
        }

        public async Task<ServiceResult<ApplicationResumeResponse>> GetMyResumeAsync(string instructorId)
        {
            var spec = new InstructorApplicationSpecifications(instructorId);

            var application = await _rafiqUnitOfWork.Repository<InstructorApplication>().GetByIdWithSpecAsync(spec);

            var storageKey = application.ResumeStorageKey;

            var resume = await _fileStorageService.GetFileAsync(storageKey, "Resumes", StorageType.Private);

            if (resume is null)
                return new ServiceResult<ApplicationResumeResponse>() { Succeeded = false, Message = "Resume is not found!" };

            return new ServiceResult<ApplicationResumeResponse>() { Succeeded = true, Data = new ApplicationResumeResponse() { Resume = resume, ContentType = "application/pdf" } };
        }
    }
}
