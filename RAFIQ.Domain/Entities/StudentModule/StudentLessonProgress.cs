using RAFIQ.Domain.Entities.CourseModule.Online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.StudentModule
{
    public class StudentLessonProgress : BaseEntity
    {
        public  bool IsCompleted { get; set; }
        public DateTime LastAccessedAt { get; set; } = DateTime.Now;
        public int LastPositionInSeconds { get; set; }
        public string StudentId { get; set; }
        public int LessonId { get; set; }
        public Lesson Lessson { get; set; }

    }
}
