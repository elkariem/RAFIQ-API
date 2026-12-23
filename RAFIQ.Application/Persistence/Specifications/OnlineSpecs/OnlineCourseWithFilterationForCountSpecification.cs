using RAFIQ.Application.DTOs.Course;
using RAFIQ.Domain.Entities.CourseModule.Online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.Online
{
    public class OnlineCourseWithFilterationForCountSpecification : BaseSpecification<OnlineCourse>
    {
        public OnlineCourseWithFilterationForCountSpecification(CourseSpecParams specParams)
             : base(crs => (string.IsNullOrEmpty(specParams.Search) || crs.Title.ToLower().Contains(specParams.Search)) &&
            (!specParams.CourseCategoryId.HasValue || crs.CourseCategoryId == specParams.CourseCategoryId.Value))
        {
            
        }

    }
}
