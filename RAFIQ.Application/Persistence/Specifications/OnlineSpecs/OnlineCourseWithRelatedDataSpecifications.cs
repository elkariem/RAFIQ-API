using RAFIQ.Application.DTOs.Course;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.Online
{
    public class OnlineCourseWithRelatedDataSpecifications : BaseSpecification<OnlineCourse>
    {
        public OnlineCourseWithRelatedDataSpecifications(string instructorId):base(course => course.InstructorId == instructorId)
        {
            AddInclude("Sections.Lessons");
        }

        public OnlineCourseWithRelatedDataSpecifications(string instructorId, int crsId): base(course => (course.InstructorId == instructorId && course.Id == crsId))
        {
            
        }

        public OnlineCourseWithRelatedDataSpecifications(CourseSpecParams specParams)
            :base(crs => (string.IsNullOrEmpty(specParams.Search) || crs.Title.ToLower().Contains(specParams.Search)) &&
            (!specParams.CourseCategoryId.HasValue || crs.CourseCategoryId == specParams.CourseCategoryId.Value))
        {
            AddInclude("Sections.Lessons");

            // Apply Sorting
            switch (specParams.Sort)
            {
                case "oldest":
                    AddOrderBy(crs => crs.CreatedAt);
                    break;
                case "latest":
                    AddOrderByDecsending(crs => crs.CreatedAt);
                    break;
                default:
                    AddOrderByDecsending(crs => crs.CreatedAt);
                    break;
            }

            // Apply Pagination
            ApplyPagination(specParams.PageSize * (specParams.PageIndex - 1), specParams.PageSize);
        }

        public OnlineCourseWithRelatedDataSpecifications(int id):base(course => course.Id == id)
        {
            AddInclude("Sections.Lessons");
        }

        public OnlineCourseWithRelatedDataSpecifications(IEnumerable<int?> crsIds) : base(crs => crsIds.Contains(crs.Id))
        {
            AddInclude("Sections.Lessons");
        }
    }
}
