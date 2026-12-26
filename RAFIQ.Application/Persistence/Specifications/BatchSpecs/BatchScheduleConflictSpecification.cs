using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.Batch
{
    public class BatchScheduleConflictSpecification: BaseSpecification<BatchSchedule>
    {
        public BatchScheduleConflictSpecification(int batchId, DaysOfWeek day, TimeOnly startTime, TimeOnly endTime)
        : base(schedule => schedule.BatchId == batchId &&
            schedule.Day == day &&
            startTime < schedule.EndTime &&
            endTime > schedule.StartTime)
        {
        }
    }
}
