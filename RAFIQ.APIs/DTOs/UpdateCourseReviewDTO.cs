using System.ComponentModel.DataAnnotations;

namespace RAFIQ.APIs.DTOs
{
    public class UpdateCourseReviewDTO
    {
        public int ReviewId { get; set; }
        [MaxLength(100)]
        public string? Comment { get; set; }
        [Range(0, 5)]
        public int Rating { get; set; }
    }
}
