using RAFIQ.Domain.Entities.StudentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.Online
{
    public class StudentLessonProgressSpecification : BaseSpecification<StudentLessonProgress>
    {
        public StudentLessonProgressSpecification(string studentId, int lessonId) : base(progress => (progress.StudentId == studentId && progress.LessonId == lessonId))
        {
        }

        public StudentLessonProgressSpecification(int courseId, string studentId)
            :base(progress => progress.StudentId == studentId
            && progress.Lessson.Section.CourseId == courseId
            )
        {
            
        }
    }
}
