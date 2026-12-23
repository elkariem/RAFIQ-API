using RAFIQ.Domain.Entities.StudentModule;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.Online
{
    public class CourseReviewSpecification : BaseSpecification<CourseReview>
    {
        public CourseReviewSpecification(string studentId, int onlineCourseId) : base(review => (review.StudentId == studentId && review.OnlineCourseId == onlineCourseId))
        {

        }

        public CourseReviewSpecification(int onlineCourseId) : base(review => review.OnlineCourseId == onlineCourseId && review.ReviewStatus != ReviewStatus.Hidden)
        {
        }
    }
}
