using RAFIQ.Application.DTOs.Profile;
using RAFIQ.Domain.Entities.StudentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.Profile
{
    public class StudentProfileSpecification : BaseSpecification<StudentProfile>
    {
        public StudentProfileSpecification(ProfileSpecParams specParams)
            : base(profile => (string.IsNullOrEmpty(specParams.Search) || profile.UserName.ToLower().Contains(specParams.Search)) &&
            (string.IsNullOrEmpty(specParams.Role) || profile.Role.Contains(specParams.Role)))
        {
            // Apply Sorting
            switch (specParams.Sort) 
            {
                case "oldest":
                    AddOrderBy(profile => profile.CreatedAt);
                    break;
                case "latest":
                    AddOrderByDecsending(profile => profile.CreatedAt);
                    break;
                default:
                    AddOrderByDecsending(profile => profile.CreatedAt);
                    break;
            }

            // Apply Pagination
            ApplyPagination(specParams.PageSize * (specParams.PageIndex - 1), specParams.PageSize);
        }

        public StudentProfileSpecification(string userId):base(profile => profile.UserId == userId)
        {
            
        }

        public StudentProfileSpecification() : base(profile => (profile.Role.Contains("Instructor")))
        {

        }
    }
}
