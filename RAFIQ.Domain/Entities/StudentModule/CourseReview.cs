using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.StudentModule
{
    public class CourseReview : BaseEntity
    {
        public string StudentId { get; set; }
        public int OnlineCourseId { get; set; }
        public string? Comment { get; set; }
        public int Rating { get; set; }
        public ReviewStatus ReviewStatus { get; set; } = ReviewStatus.Published;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

    }
}
