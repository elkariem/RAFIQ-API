using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Course;
using RAFIQ.Application.DTOs.Course.Lesson;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Course.Section;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.DTOs.Order;
using RAFIQ.Domain.Entities.PaymentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services.Core
{
    public interface IOnlineCourseService
    {
        #region Core
        Task<ServiceResult<OnlineCourseResponse>> AddOnlineCourseAsync(OnlineCourseModel model);
        Task<ServiceResult<OnlineCourseResponse>> GetOnlineCourseAsync(int id);
        Task<ServiceResult<PaginationResponse<OnlineCourseResponse>>> GetAllOnlineCoursesAsync(CourseSpecParams specParams);
        Task<ServiceResult<SectionResponse>> AddSectionAsync(SectionModel model);
        Task<ServiceResult<LessonResponse>> AddLessonAsync(LessonModel model);
        Task<ServiceResult<string>> GetLessonVideoUrlAsync(int lessonId, string studentId, string clientIp);
        #endregion

        #region Enrollment
        Task<ServiceResult<OnlineOrderResponse>> CreateOrderForOnlineEnrollmentAsync(int courseId, string studentId);
        Task<ServiceResult<bool>> CreateOnlineEnrollmentAsync(Order order);
        Task<ServiceResult<PaginationResponse<OnlineEnrollmentResponse>>> GetAllOnlineEnrollmentsAsync(OnlineEnrollmentSpecParams specParams);
        #endregion

        #region Progress
        Task<ServiceResult<bool>> CreateOrUpdateStudentLessonProgressAsync(AutoStudentLessonProgressModel model);
        Task<ServiceResult<bool>> MarkLessonAsIsCompletedAsync(MarkStudentLessonProgressModel model);
        Task<ServiceResult<StudentLessonProgressResponse>> GetStudentLessonProgressAsync(int lessonId, string studentId);
        Task<ServiceResult<StudentCourseProgressResponse>> GetStudentCourseProgressAsync(int courseId, string studentId);
        #endregion

        #region Course Review
        Task<ServiceResult<CourseReviewResponse>> AddCourseReviewAsync(CourseReviewModel model);
        Task<ServiceResult<CourseReviewResponse>> UpdateCourseReviewAsync(UpdateCourseReviewModel model);
        Task<ServiceResult<bool>> DeleteCourseReviewAsync(int id, string studentId);
        Task<ServiceResult<IEnumerable<CourseReviewResponse>>> GetAllCourseReviewsAsync(int onlineCourseId);
        #endregion
    }
}
