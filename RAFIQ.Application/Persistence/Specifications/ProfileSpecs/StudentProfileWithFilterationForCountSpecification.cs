using RAFIQ.Application.DTOs.Profile;
using RAFIQ.Domain.Entities.StudentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.ProfileSpecs
{
    public class StudentProfileWithFilterationForCountSpecification : BaseSpecification<Domain.Entities.StudentModule.StudentProfile>
    {
        public StudentProfileWithFilterationForCountSpecification(ProfileSpecParams specParams)
            : base(profile => (string.IsNullOrEmpty(specParams.Search) || profile.Role.ToLower().Contains(specParams.Search)) &&
            (string.IsNullOrEmpty(specParams.Role) || profile.Role == specParams.Role))
        {
            
        }
    }
}
