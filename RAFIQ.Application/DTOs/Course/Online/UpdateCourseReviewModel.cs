using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Course.Online
{
    public class UpdateCourseReviewModel
    {
        public string StudentId { get; set; }
        public int ReviewId { get; set; }
        [MaxLength(100)]
        public string? Comment { get; set; }
        [Range(0, 5)]
        public int Rating { get; set; }
    }
}
