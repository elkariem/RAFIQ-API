using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Profile
{
    public class UpdateStudentProfileModel
    {
        public string? Headline { get; set; }
        public ProfilePictureSnapshot? ProfilePictureSnapshot { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? City { get; set; }
        public string? Bio { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? InstagramUrl { get; set; }

        public string UserId { get; set; }
    }
}
