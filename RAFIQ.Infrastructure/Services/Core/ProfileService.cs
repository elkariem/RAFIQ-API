using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Instructor;
using RAFIQ.Application.DTOs.Profile;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Application.Persistence.Specifications.Profile;
using RAFIQ.Application.Persistence.Specifications.ProfileSpecs;
using RAFIQ.Application.Services.Core;
using RAFIQ.Application.Services.Storage;
using RAFIQ.Domain.Entities.InstructorModule;
using RAFIQ.Domain.Entities.StudentModule;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Services.Core
{
    public class ProfileService : IProfileService
    {
        private readonly IUnitOfWork _rafiqUnitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<ProfilePictureSnapshot> _profilePictureValidator;
        private readonly IFileStorageService _fileStorageService;
        private readonly ILogger<ProfileService> _logger;

        public ProfileService(IUnitOfWork rafiqUnitOfWork, IMapper mapper, IValidator<ProfilePictureSnapshot> profilePictureValidator, IFileStorageService fileStorageService, ILogger<ProfileService> logger)
        {
            _rafiqUnitOfWork = rafiqUnitOfWork;
            _mapper = mapper;
            _profilePictureValidator = profilePictureValidator;
            _fileStorageService = fileStorageService;
            _logger = logger;
        }


        public async Task<ServiceResult<PaginationResponse<StudentProfileResponse>>> GetAllProfileAsync(ProfileSpecParams specParams)
        {
            var profileSpec = new StudentProfileSpecification(specParams);

            var profiles = await _rafiqUnitOfWork.Repository<StudentProfile>().GetAllWithSpecAsync(profileSpec);

            if (!profiles.Any())
                return new ServiceResult<PaginationResponse<StudentProfileResponse>>() { Succeeded = false, Message = "Profiles are not found!" };

            var mappedProfiles = _mapper.Map<IEnumerable<StudentProfile>, IEnumerable<StudentProfileResponse>>(profiles);

            var countSpec = new StudentProfileWithFilterationForCountSpecification(specParams);

            var count = await _rafiqUnitOfWork.Repository<StudentProfile>().GetCountWithSpecAsync(countSpec);

            var response = new PaginationResponse<StudentProfileResponse>()
            {
                PageIndex = specParams.PageIndex,
                PageSize = specParams.PageSize,
                Count = count,
                Data = mappedProfiles,
            };

            return new ServiceResult<PaginationResponse<StudentProfileResponse>>() { Succeeded = true, Data = response };
        }

        public async Task<ServiceResult<IEnumerable<InstructorResponse>>> GetAllInstructorAsync()
        {
            var profileSpec = new StudentProfileSpecification();

            var profiles = await _rafiqUnitOfWork.Repository<StudentProfile>().GetAllWithSpecAsync(profileSpec);

            if (!profiles.Any())
                return new ServiceResult<IEnumerable<InstructorResponse>>() { Succeeded = false, Message = "Instructors are not found!" };

            var instructors = profiles.Where(pro => pro.Role == "Instructor:Onsite").Select(pro => new InstructorResponse()
            {
                Id = pro.UserId,
                Name = pro.UserName,
            });

            return new ServiceResult<IEnumerable<InstructorResponse>>() { Succeeded = true, Data = instructors };
        }

        public async Task<ServiceResult<StudentProfileResponse>> GetMyProfileAsync(string userId)
        {
            var spec  = new StudentProfileSpecification(userId);

            var profile = await _rafiqUnitOfWork.Repository<StudentProfile>().GetByIdWithSpecAsync(spec);

            if (profile is null)
                return new ServiceResult<StudentProfileResponse>() { Succeeded = false, Message = "Profile is not found!" };

            return new ServiceResult<StudentProfileResponse>() { Succeeded = true, Data = _mapper.Map<StudentProfile, StudentProfileResponse>(profile) };
        }

        public async Task<ServiceResult<StudentProfileResponse>> GetProfileAsync(int id)
        {
            var profile = await _rafiqUnitOfWork.Repository<StudentProfile>().GetByIdAsync(id);

            if (profile is null)
                return new ServiceResult<StudentProfileResponse>() { Succeeded = false, Message = "Profile is not found!" };

            return new ServiceResult<StudentProfileResponse>() { Succeeded = true, Data = _mapper.Map<StudentProfile, StudentProfileResponse>(profile) };
        }

        public async Task CreateProfileAsync(CreateStudentProfileModel model)
        {
            var newProfile = new Domain.Entities.StudentModule.StudentProfile
            {
                UserId = model.UserId,
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Role = model.Role,
            };
            
            await _rafiqUnitOfWork.Repository<Domain.Entities.StudentModule.StudentProfile>().AddAsync(newProfile);
            await _rafiqUnitOfWork.CompleteAsync();
        }

        public async Task<ServiceResult<StudentProfileResponse>> UpdateProfileAsync(UpdateStudentProfileModel model)
        {
            var spec = new StudentProfileSpecification(model.UserId);

            var profile = await _rafiqUnitOfWork.Repository<StudentProfile>().GetByIdWithSpecAsync(spec);

            if (profile is null)
                return new ServiceResult<StudentProfileResponse>() { Succeeded = false, Message = "Profile is not found!" };

            if (model.ProfilePictureSnapshot is not null)
            {
                var validatorResult = await _profilePictureValidator.ValidateAsync(model.ProfilePictureSnapshot);

                if (!validatorResult.IsValid)
                    throw new ValidationException(validatorResult.Errors);

                string? storageKey = null;

                try
                {
                    storageKey = await _fileStorageService.UploadAsync(model.ProfilePictureSnapshot.ProfilePicture, "ProfilePictures", model.ProfilePictureSnapshot.Name, StorageType.Public);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to store profile picture");

                    if (storageKey is not null)
                    {
                        try
                        {
                            await _fileStorageService.DeleteAsync(storageKey, "ProfilePictures", StorageType.Public);
                        }
                        catch (Exception cleanUpEx)
                        {
                            _logger.LogError(cleanUpEx, "Failed to delete Profile Picture. StorageKey: {storageKey}", storageKey);
                        }
                    }

                    return new ServiceResult<StudentProfileResponse>() { Succeeded = false, Message = "Failed to store profile picture" };
                }

                profile.ProfilePictureStorageKey = storageKey;
            }
           
            profile.Headline = model.Headline;
            profile.Bio = model.Bio;
            profile.City = model.City;
            profile.DateOfBirth = model.DateOfBirth;
            profile.FacebookUrl = model.FacebookUrl;
            profile.InstagramUrl = model.InstagramUrl;
            profile.LinkedInUrl = model.LinkedInUrl;
            profile.TwitterUrl = model.TwitterUrl;


            await _rafiqUnitOfWork.CompleteAsync();

            return new ServiceResult<StudentProfileResponse>() { Succeeded = true, Data = _mapper.Map<StudentProfile, StudentProfileResponse>(profile) };
        }

    }
}
