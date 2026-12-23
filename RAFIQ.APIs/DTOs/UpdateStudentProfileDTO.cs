using RAFIQ.Application.DTOs.Profile;

namespace RAFIQ.APIs.DTOs
{
    public class UpdateStudentProfileDTO
    {
        public string? Headline { get; set; }
        public IFormFile? ProfilePicture { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? City { get; set; }
        public string? Bio { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? InstagramUrl { get; set; }
    }
}
