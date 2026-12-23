using RAFIQ.Application.DTOs.Course.Batch;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Dashboards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Profiles
{
    public class StudentDashboard : SharedInfo
    {
        public int TotalOnlineEnrollment { get; set; }
        public int TotalBatchEnrollment { get; set; }
        public IEnumerable<OnlineCourseResponse> MyCourses { get; set; } = new HashSet<OnlineCourseResponse>();
        public IEnumerable<BatchResponse> MyBatches { get; set; } = new HashSet<BatchResponse>();
    }
}
