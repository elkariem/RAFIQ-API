using RAFIQ.Application.DTOs.Course.Batch;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Dashboards
{
    public class InstructorDashboard : SharedInfo
    {
        public int TotalCourses { get; set; }
        public int TotalBatches { get; set; }
        public int TotalOnlineEnrollment { get; set; }
        public int TotalBatchEnrollment { get; set; }
        public IEnumerable<OnlineCourseResponse> MyCourses { get; set; } = new HashSet<OnlineCourseResponse>();
        public IEnumerable<BatchResponse> MyBatches { get; set; } = new HashSet<BatchResponse>();
    }
}
