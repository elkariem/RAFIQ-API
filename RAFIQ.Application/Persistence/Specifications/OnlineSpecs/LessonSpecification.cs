using RAFIQ.Domain.Entities.CourseModule.Online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.Online
{
    public class LessonSpecification: BaseSpecification<Lesson>
    {
        public LessonSpecification(int courseId) : base(lesson => lesson.Section.CourseId == courseId)
        {
            
        }

    }
}
