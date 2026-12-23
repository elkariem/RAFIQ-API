using RAFIQ.Application.DTOs.Course;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.BatchSpecs
{
    public class BatchWithRelatedDataSpecification : BaseSpecification<Domain.Entities.CourseModule.Offline.Batch>
    {

        public BatchWithRelatedDataSpecification(string instructorId) : base(batch => batch.InstructorId == instructorId)
        {
            AddInclude(batch => batch.BatchSchedules);
        }

        public BatchWithRelatedDataSpecification(CourseSpecParams specParams)
             : base(batch => (string.IsNullOrEmpty(specParams.Search) || batch.CourseTitle.ToLower().Contains(specParams.Search)) &&
            (!specParams.CourseCategoryId.HasValue || batch.CourseCategoryId == specParams.CourseCategoryId.Value))
        {
            AddInclude(batch => batch.BatchSchedules);

            // Apply Sorting
            switch (specParams.Sort)
            {
                case "oldest":
                    AddOrderBy(batch => batch.StartDate);
                    break;
                case "latest":
                    AddOrderByDecsending(batch => batch.StartDate);
                    break;
                default:
                    AddOrderByDecsending(batch => batch.StartDate);
                    break;
            }

            // Apply Pagination
            ApplyPagination(specParams.PageSize * (specParams.PageIndex - 1), specParams.PageSize);
        }
        public BatchWithRelatedDataSpecification(int id):base(batch => batch.Id == id)
        {
            AddInclude(batch => batch.BatchSchedules);
        }

        public BatchWithRelatedDataSpecification(IEnumerable<int?> batchesIds) : base(batch => batchesIds.Contains(batch.Id))
        {
            AddInclude(batch => batch.BatchSchedules);
        }

    }
}
