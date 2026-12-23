using RAFIQ.Domain.Entities.InstructorModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.InstructorApplicationSpecs
{
    public class JobRoleSpecification : BaseSpecification<JobRole>
    {
        public JobRoleSpecification() : base(jr => jr.IsActive == true)
        {
            
        }
    }
}
