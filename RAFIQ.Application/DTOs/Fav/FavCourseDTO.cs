using RAFIQ.Domain.Enums;

namespace RAFIQ.Application.DTOs.Fav
{
    public class FavCourseDTO
    {
        public string WishlistId { get; set; }
        public int FavCourseId { get; set; }
        public CourseType CourseType { get; set; }
    }
}
