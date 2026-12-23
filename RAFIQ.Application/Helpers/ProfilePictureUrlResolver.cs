using AutoMapper;
using Microsoft.Extensions.Options;
using RAFIQ.Application.Configurations;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Profile;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Entities.StudentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Helpers
{
    public class ProfilePictureUrlResolver : IValueResolver<Domain.Entities.StudentModule.StudentProfile, StudentProfileResponse, string?>
    {
        private readonly IOptions<ProfilePictureOptions> _options;

        public ProfilePictureUrlResolver(IOptions<ProfilePictureOptions> options)
        {
            _options = options;
        }
        public string? Resolve(Domain.Entities.StudentModule.StudentProfile source, StudentProfileResponse destination, string destMember, ResolutionContext context)
        {
            if(source.ProfilePictureStorageKey is null)
                return null;

            return $"{_options.Value.BaseUrl}{source.ProfilePictureStorageKey}";
        }
    }
}
