using RAFIQ.Domain.Entities.CourseModule.Online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.OnlineSpecs
{
    public class LessonWithRelatedDataSpecification : BaseSpecification<Lesson>
    {
        public LessonWithRelatedDataSpecification(int lessonId): base(lesson => lesson.Id == lessonId)
        {
            AddInclude(lesson => lesson.Section);
        }
    }
}
