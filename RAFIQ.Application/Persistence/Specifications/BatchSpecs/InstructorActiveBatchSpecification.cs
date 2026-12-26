using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.BatchSpecs
{
    public class InstructorActiveBatchSpecification: BaseSpecification<Domain.Entities.CourseModule.Offline.Batch>
    {
        public InstructorActiveBatchSpecification(string instructorId, DateOnly newBatchStartDate)
            : base(batch => batch.InstructorId == instructorId && batch.EndDate >= newBatchStartDate)
        {
        }
    }

}
