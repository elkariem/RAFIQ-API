using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Course;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services.Core
{
    public interface ICourseCategoryService
    {
        Task<ServiceResult<IEnumerable<CourseCategoryResponse>>> GetAllCourseCategoryAsync();
    }
}
