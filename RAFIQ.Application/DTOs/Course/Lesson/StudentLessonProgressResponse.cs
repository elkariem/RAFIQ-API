using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Course.Lesson
{
    public class StudentLessonProgressResponse
    {
        public bool IsCompleted { get; set; }
        public DateTime LastAccessedAt { get; set; }
        public int LastPositionInSeconds { get; set; }
        public string StudentId { get; set; }
        public int LessonId { get; set; }
    }
}
