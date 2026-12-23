using RAFIQ.Domain.Entities.CourseModule.Offline;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.BatchSpecs
{
    public class BatchWithRoundSpecification : BaseSpecification<Domain.Entities.CourseModule.Offline.Batch>
    {
        public BatchWithRoundSpecification(int round):base(batch => batch.Round == round)
        {
            
        }
    }
}
