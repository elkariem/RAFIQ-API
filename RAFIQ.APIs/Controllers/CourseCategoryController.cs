using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.Application.DTOs.Course;
using RAFIQ.Application.Services.Core;

namespace RAFIQ.APIs.Controllers
{
    public class CourseCategoryController : ApisControllerBase
    {
        private readonly ICourseCategoryService _courseCategoryService;

        public CourseCategoryController(ICourseCategoryService courseCategoryService)
        {
            _courseCategoryService = courseCategoryService;
        }

        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<CourseCategoryResponse>>> GetAllCategory()
        {
            var result = await _courseCategoryService.GetAllCourseCategoryAsync();

            return Ok(result.Data);
        }
    }
}
