using RAFIQ.Domain.Entities.CourseModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications
{
    public class CourseCategorySpecification : BaseSpecification<CourseCategory>
    {
        public CourseCategorySpecification():base(category => category.IsActive == true)
        {
            
        }
    }
}
