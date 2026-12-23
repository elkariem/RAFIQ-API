using System.ComponentModel.DataAnnotations;

namespace RAFIQ.APIs.DTOs
{
    public class CourseReviewDTO
    {
        public int OnlineCourseId { get; set; }
        [MaxLength(100)]
        public string? Comment { get; set; }
        [Range(0, 5)]
        public int Rating { get; set; }
    }
}
