using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Domain.Entities.StudentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.Online
{
    public class OnlineEnrollmentSpecifications : BaseSpecification<Enrollment>
    {
        public OnlineEnrollmentSpecifications(string stdId):base(enroll => (enroll.StudentId == stdId && enroll.CourseId != null))
        {
            
        }
        public OnlineEnrollmentSpecifications(OnlineEnrollmentSpecParams specParams) : base(enroll => enroll.CourseId != null)
        {
            // Apply Sorting
            switch (specParams.Sort)
            {
                case "oldest":
                    AddOrderBy(enroll => enroll.EnrollmentDate);
                    break;
                case "latest":
                    AddOrderByDecsending(enroll => enroll.EnrollmentDate);
                    break;
                default:
                    AddOrderByDecsending(enroll => enroll.EnrollmentDate);
                    break;
            }

            // Apply Pagination
            ApplyPagination(specParams.PageSize * (specParams.PageIndex - 1), specParams.PageSize);
        }

        public OnlineEnrollmentSpecifications() : base(enroll => enroll.CourseId != null)
        {
            
        }

        public OnlineEnrollmentSpecifications(string stdId, int crsId):base(enroll => (enroll.StudentId == stdId && enroll.CourseId == crsId))
        {
            
        }

        public OnlineEnrollmentSpecifications(IEnumerable<int?> crsIds) : base(enroll => crsIds.Contains(enroll.CourseId))
        {
            
        }

    }
}
