using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.APIs.DTOs;
using RAFIQ.APIs.Errors;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Course;
using RAFIQ.Application.DTOs.Course.Lesson;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Course.Section;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.DTOs.Order;
using RAFIQ.Application.Services.Core;
using System.Security.Claims;

namespace RAFIQ.APIs.Controllers
{
    public class OnlineCourseController : ApisControllerBase
    {
        private readonly IOnlineCourseService _courseService;

        public OnlineCourseController(IOnlineCourseService courseService)
        {
            _courseService = courseService;
        }

        #region Core
        [HttpGet("courses")]
        public async Task<ActionResult<PaginationResponse<OnlineCourseResponse>>> GetAllCourses([FromQuery] CourseSpecParams specParams)
        {
            var result = await _courseService.GetAllOnlineCoursesAsync(specParams);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OnlineCourseResponse>> GetCourse(int id)
        {
            var result = await _courseService.GetOnlineCourseAsync(id);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

        [HttpPost("course")]
        [Authorize(Roles = "Instructor")]
        public async Task<ActionResult<OnlineCourseResponse>> AddCourse([FromForm] OnlineCourseDTO course)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var newCourse = new OnlineCourseModel()
            {
                InstructorId = userId,
                Title = course.Title,
                Description = course.Description,
                OnlineCoursePrice = course.OnlineCoursePrice,
                ThumbnailSnapshot = new ThumbnailSnapshot() { Thumbnail = course.Thumbnail.OpenReadStream(), Name = course.Thumbnail.FileName, Length = course.Thumbnail.Length },
                CourseCategoryId = course.CourseCategoryId
            };

            var result = await _courseService.AddOnlineCourseAsync(newCourse);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpPost("section")]
        [Authorize(Roles = "Instructor")]
        public async Task<ActionResult<SectionResponse>> AddSection(SectionDTO section)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var newSection = new SectionModel()
            {
                Title = section.Title,
                IsBonus = section.IsBonus,
                CourseId = section.CourseId,
                InstructorId = userId
            };

            var result = await _courseService.AddSectionAsync(newSection);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpPost("lesson")]
        [Authorize(Roles = "Instructor")]
        public async Task<ActionResult<LessonResponse>> AddLesson([FromForm] LessonDTO lesson)
        {
            var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var newlesson = new LessonModel()
            {
                Title = lesson.Title,
                Description = lesson.Description,
                VideoSnapshot = new VideoSnapshot() { Video = lesson.Video.OpenReadStream(), Name = lesson.Video.FileName, ContentType = lesson.Video.ContentType, Length = lesson.Video.Length },
                SectionId = lesson.SectionId,
                InstructorId = UserId,
            };

            var result = await _courseService.AddLessonAsync(newlesson);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("lessons/{lessonId:int}/video")]
        [Authorize]
        public async Task<ActionResult<string>> GetLessonVideo(int lessonId)
        {
            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString();

            if (clientIp is null)
                return BadRequest(new ApiResponse(400, "Unable to determine client IP address."));

            var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _courseService.GetLessonVideoUrlAsync(lessonId, UserId, clientIp);

            if (!result.Succeeded)
                return NotFound(result.Message);

            return Ok(result.Data);
        }
        #endregion

        #region Enrollment
        [HttpPost("{courseId:int}/online-order")]
        [Authorize(Roles = "Student,Instructor")]
        public async Task<ActionResult<OnlineOrderResponse>> AddOrderForOnlineEnrollment(int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _courseService.CreateOrderForOnlineEnrollmentAsync(courseId, userId);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);

        }

        [HttpGet("online-enrollments")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PaginationResponse<OnlineEnrollmentResponse>>> GetAllOnlineEnrollments([FromQuery] OnlineEnrollmentSpecParams specParams)
        {
            var result = await _courseService.GetAllOnlineEnrollmentsAsync(specParams);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }
        #endregion

        #region Progress

        [HttpGet("{courseId:int}/student-course-progress")]
        [Authorize(Roles = "Student,Instructor")]
        public async Task<ActionResult<StudentCourseProgressResponse>> GetStudentCourseProgress(int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _courseService.GetStudentCourseProgressAsync(courseId, userId);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("lessons/{lessonId:int}/student-lesson-progress")]
        [Authorize(Roles = "Student,Instructor")]
        public async Task<ActionResult<StudentLessonProgressResponse>> GetStudentLessonProgress(int lessonId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _courseService.GetStudentLessonProgressAsync(lessonId, userId);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

        [HttpPost("lessons/student-lesson-progress")]
        [Authorize(Roles = "Student,Instructor")]
        public async Task<ActionResult<StudentLessonProgressResponse>> AddStudentLessonProgress(AutoStudentLessonProgressDTO model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var studentProgress = new AutoStudentLessonProgressModel()
            {
                StudentId = userId,
                LessonId = model.LessonId,
                CurrentTimeInSeconds = model.CurrentTimeInSeconds
            };

            var result = await _courseService.CreateOrUpdateStudentLessonProgressAsync(studentProgress);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Message);
        }

        [HttpPost("lessons/mark-isCompleted-lesson")]
        [Authorize(Roles = "Student,Instructor")]
        public async Task<ActionResult<StudentLessonProgressResponse>> MarkAsIsCompleted(MarkStudentLessonProgressDTO model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var studentProgress = new MarkStudentLessonProgressModel()
            {
                StudentId = userId,
                LessonId = model.LessonId,
                IsCompleted = model.IsCompleted
            };

            var result = await _courseService.MarkLessonAsIsCompletedAsync(studentProgress);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Message);
        }
        #endregion

        #region Review
        [HttpGet("{onlineCourseId:int}/course-reviews")]
        public async Task<ActionResult<IEnumerable<CourseReviewResponse>>> GetAllCourseReviews(int onlineCourseId)
        {
            var result = await _courseService.GetAllCourseReviewsAsync(onlineCourseId);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

        [HttpPost("course-review")]
        [Authorize(Roles = "Student,Instructor")]
        public async Task<ActionResult<CourseReviewResponse>> AddReview(CourseReviewDTO model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var courseReviewModel = new CourseReviewModel()
            {
                OnlineCourseId = model.OnlineCourseId,
                StudentId = userId,
                Comment = model.Comment,
                Rating = model.Rating
            };

            var result = await _courseService.AddCourseReviewAsync(courseReviewModel);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpPut("course-review")]
        [Authorize(Roles = "Student,Instructor")]
        public async Task<ActionResult<CourseReviewResponse>> UpdateReview(UpdateCourseReviewDTO model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var updateCourseReviewModel = new UpdateCourseReviewModel()
            {
                ReviewId = model.ReviewId,
                StudentId = userId,
                Comment = model.Comment,
                Rating = model.Rating
            };

            var result = await _courseService.UpdateCourseReviewAsync(updateCourseReviewModel);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpDelete("course-review/{reviewId:int}")]
        [Authorize(Roles = "Student,Admin")]
        public async Task<ActionResult<string>> DeleteReview(int reviewId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _courseService.DeleteCourseReviewAsync(reviewId, userId);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Message);
        }
        #endregion
    }
}
