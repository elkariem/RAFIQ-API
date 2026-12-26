using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RAFIQ.APIs.DTOs
{
    public class BatchDTO
    {
        public string CourseTitle { get; set; }
        public string Description { get; set; }
        public IFormFile ThumbnailSnapshot { get; set; } //file with data
        public int Round { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public LocationSnapShot LocationSnapShot { get; set; }

        [Range(typeof(decimal), "50", "79228162514264337593543950335", ErrorMessage = "Bath price must be greater than 49.")]
        public decimal Price { get; set; }
        public BatchStatus BatchStatus { get; set; }
        [Range(5, int.MaxValue, ErrorMessage = "Max capacity must be at least 5.")]
        public int MaxCapacity { get; set; }

        public int CourseCategoryId { get; set; }
        public string InstructorId { get; set; }
    }
}
