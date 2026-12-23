using RAFIQ.Application.DTOs.Course;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.BatchSpecs
{
    public class BatchWithFilterationForCountSpecification : BaseSpecification<Domain.Entities.CourseModule.Offline.Batch>
    {
        public BatchWithFilterationForCountSpecification(CourseSpecParams specParams)
            : base(batch => (string.IsNullOrEmpty(specParams.Search) || batch.CourseTitle.ToLower().Contains(specParams.Search)) &&
            (!specParams.CourseCategoryId.HasValue || batch.CourseCategoryId == specParams.CourseCategoryId.Value))
        {
            
        }
    }
}
