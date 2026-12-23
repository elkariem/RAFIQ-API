using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Course.Online
{
    public class StudentCourseProgressResponse
    {
        public int CourseId { get; set; }
        public string StudentId { get; set; }
        public int TotalLessonCompleted { get; set; }
        public int TotalLessons { get; set; }
    }
}
