using RAFIQ.Application.DTOs.Course.Batch;
using RAFIQ.Domain.Entities.StudentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.Batch
{
    public class BatchEnrollmentSpecifications : BaseSpecification<Enrollment>
    {

        public BatchEnrollmentSpecifications(string stdId) : base(enroll => (enroll.StudentId == stdId && enroll.BatchId != null))
        {
            
        }

        public BatchEnrollmentSpecifications(string stdId, int batchId) : base(enroll => (enroll.StudentId == stdId && enroll.BatchId == batchId))
        {

        }

        public BatchEnrollmentSpecifications(BatchEnrollmentSpecParams specParams) :base(enroll => enroll.BatchId != null)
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

        public BatchEnrollmentSpecifications() : base(enroll => enroll.BatchId != null)
        {
            
        }

        public BatchEnrollmentSpecifications(IEnumerable<int?> batchIds) : base(enroll => batchIds.Contains(enroll.BatchId))
        {

        }
    }
}
