using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Course.Lesson
{
    public class AutoStudentLessonProgressModel
    {
        public int CurrentTimeInSeconds { get; set; }
        public int LessonId { get; set; }
        public string StudentId { get; set; }
    }
}
