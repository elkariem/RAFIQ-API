using AutoMapper;
using FFMpegCore;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Course;
using RAFIQ.Application.DTOs.Course.Lesson;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Course.Section;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.DTOs.Order;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Application.Persistence.Specifications.Online;
using RAFIQ.Application.Persistence.Specifications.OnlineSpecs;
using RAFIQ.Application.Persistence.Specifications.OrderSpecs;
using RAFIQ.Application.Persistence.Specifications.PaymentSpecs;
using RAFIQ.Application.Services.Core;
using RAFIQ.Application.Services.Storage;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Entities.PaymentModule;
using RAFIQ.Domain.Entities.StudentModule;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Identity;
using System.Data;

namespace RAFIQ.Infrastructure.Services.Core
{
    public class OnlineCourseService : IOnlineCourseService
    {
        private readonly IUnitOfWork _rafiqUnitOfWork;
        private readonly IVideoStorageService _videoStorageService;
        private readonly IFileStorageService _fileStorageService;
        private readonly IValidator<VideoSnapshot> _vidValidator;
        private readonly IValidator<ThumbnailSnapshot> _thumbValidator;
        private readonly IMapper _mapper;
        private readonly ILogger<OnlineCourseService> _logger;
        private readonly UserManager<AppUser> _userManager;

        public OnlineCourseService(IUnitOfWork rafiqUnitOfWork, IVideoStorageService videoStorageService, IFileStorageService fileStorageService, IValidator<VideoSnapshot> vidValidator, IValidator<ThumbnailSnapshot> thumbValidator, IMapper mapper, ILogger<OnlineCourseService> logger, UserManager<AppUser> userManager)
        {
            _rafiqUnitOfWork = rafiqUnitOfWork;
            _videoStorageService = videoStorageService;
            _fileStorageService = fileStorageService;
            _vidValidator = vidValidator;
            _thumbValidator = thumbValidator;
            _mapper = mapper;
            _logger = logger;
            _userManager = userManager;
        }

        #region Core
        public async Task<ServiceResult<OnlineCourseResponse>> GetOnlineCourseAsync(int id)
        {
            var spec = new OnlineCourseWithRelatedDataSpecifications(id);

            var course = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdWithSpecAsync(spec);

            if (course == null)
                return new ServiceResult<OnlineCourseResponse>() { Succeeded = false, Message = "Course not found." };

            var onlineCourse = _mapper.Map<OnlineCourse, OnlineCourseResponse>(course);

            return new ServiceResult<OnlineCourseResponse>() { Succeeded = true, Data = onlineCourse };
        }

        public async Task<ServiceResult<PaginationResponse<OnlineCourseResponse>>> GetAllOnlineCoursesAsync([FromQuery] CourseSpecParams specParams)
        {
            var spec = new OnlineCourseWithRelatedDataSpecifications(specParams);

            var courses = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetAllWithSpecAsync(spec);

            if (!courses.Any())
                return new ServiceResult<PaginationResponse<OnlineCourseResponse>>() { Succeeded = false, Message = "No courses found." };

            var onlineCourses = _mapper.Map<IEnumerable<OnlineCourse>, IEnumerable<OnlineCourseResponse>>(courses);

            var countSpec = new OnlineCourseWithFilterationForCountSpecification(specParams);

            var count = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetCountWithSpecAsync(countSpec);

            var response = new PaginationResponse<OnlineCourseResponse>()
            {
                PageIndex = specParams.PageIndex,
                PageSize = specParams.PageSize,
                Count = count,
                Data = onlineCourses
            };

            return new ServiceResult<PaginationResponse<OnlineCourseResponse>>() { Succeeded = true, Data = response };
        }

        public async Task<ServiceResult<OnlineCourseResponse>> AddOnlineCourseAsync(OnlineCourseModel model)
        {
            var validatorResult = await _thumbValidator.ValidateAsync(model.ThumbnailSnapshot);

            if (!validatorResult.IsValid)
                throw new ValidationException(validatorResult.Errors);

            var realCourseCategory = await _rafiqUnitOfWork.Repository<CourseCategory>().GetByIdAsync(model.CourseCategoryId);

            if (realCourseCategory is null || !realCourseCategory.IsActive)
                return new ServiceResult<OnlineCourseResponse>() { Succeeded = false, Message = "Selected Course Category is not available." };

            string? storageKey = null;

            try
            {
                storageKey = await _fileStorageService.UploadAsync(model.ThumbnailSnapshot.Thumbnail, "Thumbnails", model.ThumbnailSnapshot.Name, StorageType.Public);

                var newCourse = new OnlineCourse()
                {
                    Title = model.Title,
                    Description = model.Description,
                    OnlineCoursePrice = model.OnlineCoursePrice,
                    ThumbnailStorageKey = storageKey,
                    InstructorId = model.InstructorId,
                    CourseCategoryId = model.CourseCategoryId,
                };

                await _rafiqUnitOfWork.Repository<OnlineCourse>().AddAsync(newCourse);
                await _rafiqUnitOfWork.CompleteAsync();
                return new ServiceResult<OnlineCourseResponse> { Succeeded = true, Data = _mapper.Map<OnlineCourse, OnlineCourseResponse>(newCourse) };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create online course for Course Category {CourseCategory}", model.CourseCategoryId);

                if (storageKey is not null)
                {
                    try
                    {
                        await _fileStorageService.DeleteAsync(storageKey, "Thumbnails", StorageType.Public);
                    }
                    catch (Exception cleanUpEx)
                    {
                        _logger.LogError(cleanUpEx, "Failed to delete Thumbnail. StorageKey: {storageKey}", storageKey);
                    }
                }
                return new ServiceResult<OnlineCourseResponse>() { Succeeded = false, Message = "Course creation failed." };
            }
        }

        public async Task<ServiceResult<SectionResponse>> AddSectionAsync(SectionModel model)
        {
            var realCourse = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdAsync(model.CourseId);

            if (realCourse == null)
                return new ServiceResult<SectionResponse>() { Succeeded = false, Message = "Course not found." };

            if (realCourse.InstructorId != model.InstructorId)
                return new ServiceResult<SectionResponse>() { Succeeded = false, Message = "You are not authorized to add sections to this course." };

            var section = new Section()
            {
                Title = model.Title,
                IsBonus = model.IsBonus,
                CourseId = model.CourseId,
            };

            await _rafiqUnitOfWork.Repository<Section>().AddAsync(section);
            await _rafiqUnitOfWork.CompleteAsync();

            return new ServiceResult<SectionResponse>() { Succeeded = true, Data = _mapper.Map<Section, SectionResponse>(section) };
        }

        public async Task<ServiceResult<LessonResponse>> AddLessonAsync(LessonModel model)
        {
            var spec = new SectionWithRelatedDataSpecification(model.SectionId);

            var realSection = await _rafiqUnitOfWork.Repository<Section>().GetByIdWithSpecAsync(spec);

            if (realSection is null)
                return new ServiceResult<LessonResponse>() { Succeeded = false, Message = "Section not found." };

            if (realSection.Course.InstructorId != model.InstructorId)
                return new ServiceResult<LessonResponse>() { Succeeded = false, Message = "You are not authorized to add lessons to this section." };

            var validatorResult = await _vidValidator.ValidateAsync(model.VideoSnapshot);

            if (!validatorResult.IsValid)
                throw new ValidationException(validatorResult.Errors);

            var mediaInfo = await FFProbe.AnalyseAsync(model.VideoSnapshot.Video);

            int durationInSeconds = (int)Math.Ceiling(mediaInfo.Duration.TotalSeconds);

            string? storageKey = null;

            try
            {
                model.VideoSnapshot.Video.Position = 0;

                storageKey = await _videoStorageService.UploadAsync(model.VideoSnapshot.Video, model.VideoSnapshot.ContentType, model.VideoSnapshot.Name);

                var lesson = new Lesson()
                {
                    Title = model.Title,
                    Description = model.Description,
                    VideoStorageKey = storageKey,
                    DurationInSeconds = durationInSeconds,
                    SectionId = model.SectionId,
                };

                await _rafiqUnitOfWork.Repository<Lesson>().AddAsync(lesson);
                await _rafiqUnitOfWork.CompleteAsync();

                return new ServiceResult<LessonResponse>() { Succeeded = true, Data = _mapper.Map<Lesson, LessonResponse>(lesson) };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create Lesson");

                if (storageKey is not null)
                {
                    try
                    {
                        await _videoStorageService.DeleteAsync(storageKey);
                    }
                    catch (Exception cleanUpEx)
                    {
                        _logger.LogError(cleanUpEx, "Failed to delete Video. StorageKey: {storageKey}", storageKey);
                    }
                }
                return new ServiceResult<LessonResponse>() { Succeeded = false, Message = "Lesson creation failed." };
            }

        }

        public async Task<ServiceResult<string>> GetLessonVideoUrlAsync(int lessonId, string userId, string clientIp)
        {
            var lessonSpec = new LessonWithRelatedDataSpecification(lessonId); 

            var lesson = await _rafiqUnitOfWork.Repository<Lesson>().GetByIdWithSpecAsync(lessonSpec);

            if (lesson is null)
                return new ServiceResult<string>() { Succeeded = false, Message = "Lesson not found." };

            var crsId = lesson.Section.CourseId;

            var enrollSpec = new OnlineEnrollmentSpecifications(userId, crsId);

            var enroll = _rafiqUnitOfWork.Repository<Enrollment>().GetByIdWithSpecAsync(enrollSpec);

            if (enroll is null)
            {
                var courseSpec = new OnlineCourseWithRelatedDataSpecifications(userId, crsId);

                var course = _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdWithSpecAsync(courseSpec);

                if (course is null)
                    return new ServiceResult<string>() { Succeeded = true, Message = "It's not allow to access the lesson" };
            }

            var videoUrl = await _videoStorageService.GenerateReadSasUrlAsync(lesson.VideoStorageKey, clientIp, expirationMinutes: 15);

            return new ServiceResult<string>() {Succeeded = true, Data = videoUrl};
        }
        #endregion

        #region Enrollment
        public async Task<ServiceResult<OnlineOrderResponse>> CreateOrderForOnlineEnrollmentAsync(int courseId, string studentId)
        {
            var course = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdAsync(courseId);

            if (course is null)
                return new ServiceResult<OnlineOrderResponse>() { Succeeded = false, Message = "Course is not found!" };

            if (course.OnlineCourseStatus != OnlineCourseStatus.Available)
                return new ServiceResult<OnlineOrderResponse>() { Succeeded = false, Message = "Course is not available now." };

            var spec = new OnlineOrderSpecifications(studentId, courseId);

            var existingOrder = await _rafiqUnitOfWork.Repository<Order>().GetByIdWithSpecAsync(spec);

            if (existingOrder is not null)
            {
                if (existingOrder.OrderStatus == OrderStatus.Paid)
                    return new ServiceResult<OnlineOrderResponse>() { Succeeded = false, Message = "You are already paid this course!" };

                if (existingOrder.OrderStatus == OrderStatus.PendingPayment)
                    return new ServiceResult<OnlineOrderResponse>() { Succeeded = true, Message = "You are already ordered, Go to payment!", Data = _mapper.Map<Order, OnlineOrderResponse>(existingOrder) };
            }

            var courseOrder = new Order()
            {
                Amount = course.OnlineCoursePrice,
                CourseId = courseId,
                StudentId = studentId
            };

            await _rafiqUnitOfWork.Repository<Order>().AddAsync(courseOrder);
            await _rafiqUnitOfWork.CompleteAsync();

            return new ServiceResult<OnlineOrderResponse>() { Succeeded = true, Message = "Created successfully, Go to payment :)", Data = _mapper.Map<Order, OnlineOrderResponse>(courseOrder) };
        }

        public async Task<ServiceResult<bool>> CreateOnlineEnrollmentAsync(Order order)
        {
            if (order is null)
            {
                return new ServiceResult<bool>
                {
                    Succeeded = false,
                    Message = "Order not found."
                };
            }

            if (order.OrderStatus != OrderStatus.Paid ||
                order.CourseId is null ||
                order.BatchId is not null)
            {
                return new ServiceResult<bool>
                {
                    Succeeded = false,
                    Message = "Invalid paid course order."
                };
            }

            var paymentSpec = new PaymentWithAttemptsSpecification(order.Id);

            var payment = await _rafiqUnitOfWork.Repository<Domain.Entities.PaymentModule.Payment>().GetByIdWithSpecAsync(paymentSpec);

            if (payment is null || payment.PaymentStatus != PaymentStatus.Succeeded)
            {
                return new ServiceResult<bool>
                {
                    Succeeded = false,
                    Message = "Payment has not been completed successfully."
                };
            }

            var course = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdAsync(order.CourseId.Value);

            if (course is null)
            {
                return new ServiceResult<bool>
                {
                    Succeeded = false,
                    Message = "Course not found."
                };
            }

            if (course.OnlineCourseStatus != OnlineCourseStatus.Available)
            {
                return new ServiceResult<bool>
                {
                    Succeeded = false,
                    Message = "Course is not available."
                };
            }

            var enrollmentSpec = new OnlineEnrollmentSpecifications(order.StudentId, course.Id);

            var existingEnrollment = await _rafiqUnitOfWork.Repository<Enrollment>().GetByIdWithSpecAsync(enrollmentSpec);

            if (existingEnrollment is not null)
            {
                if (existingEnrollment.EnrollmentStatus == EnrollmentStatus.Active)
                {
                    return new ServiceResult<bool>
                    {
                        Succeeded = true,
                        Data = true,
                        Message = "Student is already enrolled in this course."
                    };
                }

                existingEnrollment.EnrollmentStatus = EnrollmentStatus.Active;
            }
            else
            {
                var enrollment = new Enrollment
                {
                    StudentId = order.StudentId,
                    CourseId = course.Id,
                    BatchId = null,
                    EnrollmentStatus = EnrollmentStatus.Active
                };

                await _rafiqUnitOfWork.Repository<Enrollment>().AddAsync(enrollment);
            }

            return new ServiceResult<bool>
            {
                Succeeded = true,
                Data = true,
                Message = "Student enrolled successfully."
            };
        }

        public async Task<ServiceResult<PaginationResponse<OnlineEnrollmentResponse>>> GetAllOnlineEnrollmentsAsync(OnlineEnrollmentSpecParams specParams)
        {
            var spec = new OnlineEnrollmentSpecifications(specParams);

            var enrollments = await _rafiqUnitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(spec);

            if (!enrollments.Any())
                return new ServiceResult<PaginationResponse<OnlineEnrollmentResponse>>() { Succeeded = false, Message = "No online enrollments found." };

            var mappedEnrollment = _mapper.Map<IEnumerable<Enrollment>, IEnumerable<OnlineEnrollmentResponse>>(enrollments);

            var response = new PaginationResponse<OnlineEnrollmentResponse>()
            {
                PageIndex = specParams.PageIndex,
                PageSize = specParams.PageSize,
                Count = enrollments.Count(),
                Data = mappedEnrollment
            };

            return new ServiceResult<PaginationResponse<OnlineEnrollmentResponse>>() { Succeeded = true, Data = response };
        }
        #endregion

        #region Progress

        public async Task<ServiceResult<bool>> CreateOrUpdateStudentLessonProgressAsync(AutoStudentLessonProgressModel model)
        {
            var lesson = await _rafiqUnitOfWork.Repository<Lesson>().GetByIdAsync(model.LessonId);

            if (lesson is null)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Lesson is not found!" };

            if (model.CurrentTimeInSeconds < 0 || model.CurrentTimeInSeconds > lesson.DurationInSeconds)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid video position!" };

            var isAutomaticallyCompleted = false;

            if (lesson.DurationInSeconds >= 20)
                isAutomaticallyCompleted = (lesson.DurationInSeconds - model.CurrentTimeInSeconds) <= 5;
            else
                isAutomaticallyCompleted = (lesson.DurationInSeconds == model.CurrentTimeInSeconds);

            var existingProgressSpec = new StudentLessonProgressSpecification(model.StudentId, model.LessonId);

            var existingProgress = await _rafiqUnitOfWork.Repository<StudentLessonProgress>().GetByIdWithSpecAsync(existingProgressSpec);

            if (existingProgress is null)
            {
                var newProgress = new StudentLessonProgress()
                {
                    StudentId = model.StudentId,
                    LessonId = model.LessonId,
                    IsCompleted = isAutomaticallyCompleted,
                    LastAccessedAt = DateTime.Now,
                    LastPositionInSeconds = model.CurrentTimeInSeconds,
                };

                await _rafiqUnitOfWork.Repository<StudentLessonProgress>().AddAsync(newProgress);
            }
            else
            {
                existingProgress.LastPositionInSeconds = model.CurrentTimeInSeconds;
                existingProgress.LastAccessedAt = DateTime.Now;

                if (isAutomaticallyCompleted)
                    existingProgress.IsCompleted = (existingProgress.IsCompleted != true) ? isAutomaticallyCompleted : true;
            }

            await _rafiqUnitOfWork.CompleteAsync();

            return new ServiceResult<bool>() { Succeeded = true, Message = "Lesson progress updated successfully." };
        }

        public async Task<ServiceResult<bool>> MarkLessonAsIsCompletedAsync(MarkStudentLessonProgressModel model)
        {
            var lesson = await _rafiqUnitOfWork.Repository<Lesson>().GetByIdAsync(model.LessonId);

            if (lesson is null)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Lesson is not found!" };

            var existingProgressSpec = new StudentLessonProgressSpecification(model.StudentId, model.LessonId);

            var existingProgress = await _rafiqUnitOfWork.Repository<StudentLessonProgress>().GetByIdWithSpecAsync(existingProgressSpec);

            if (existingProgress is null)
            {
                var newProgress = new StudentLessonProgress()
                {
                    StudentId = model.StudentId,
                    LessonId = model.LessonId,
                    IsCompleted = model.IsCompleted,
                    LastAccessedAt = DateTime.Now,
                };

                await _rafiqUnitOfWork.Repository<StudentLessonProgress>().AddAsync(newProgress);
            }
            else
            {
                existingProgress.IsCompleted = model.IsCompleted;
                existingProgress.LastAccessedAt = DateTime.Now;
            }

            await _rafiqUnitOfWork.CompleteAsync();

            return new ServiceResult<bool>() { Succeeded = true, Message = "Lesson progress updated successfully." };
        }

        public async Task<ServiceResult<StudentLessonProgressResponse>> GetStudentLessonProgressAsync(int lessonId, string studentId)
        {
            var lesson = await _rafiqUnitOfWork.Repository<Lesson>().GetByIdAsync(lessonId);

            if (lesson is null)
                return new ServiceResult<StudentLessonProgressResponse>() { Succeeded = false, Message = "Lesson is not found!" };

            var spec = new StudentLessonProgressSpecification(studentId, lessonId);

            var lessonProgress = await _rafiqUnitOfWork.Repository<StudentLessonProgress>().GetByIdWithSpecAsync(spec);

            if (lessonProgress is null)
                return new ServiceResult<StudentLessonProgressResponse>() { Succeeded = false, Message = "Lesson progress not found!" };

            return new ServiceResult<StudentLessonProgressResponse>() { Succeeded = true, Data = _mapper.Map<StudentLessonProgress, StudentLessonProgressResponse>(lessonProgress) };
        }

        public async Task<ServiceResult<StudentCourseProgressResponse>> GetStudentCourseProgressAsync(int courseId, string studentId)
        {
            var course = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdAsync(courseId);

            if (course is null)
                return new ServiceResult<StudentCourseProgressResponse>() { Succeeded = false, Message = "Course not found" };

            var progressSpec = new StudentLessonProgressSpecification(courseId, studentId);

            var lessonsProgress = await _rafiqUnitOfWork.Repository<StudentLessonProgress>().GetAllWithSpecAsync(progressSpec);

            if (!lessonsProgress.Any())
                return new ServiceResult<StudentCourseProgressResponse>() { Succeeded = false, Message = "Lesson progress not found!" };

            var completedLessons = lessonsProgress.Count(x => x.IsCompleted);

            var lessonSpec = new LessonSpecification(courseId); 

            var totalLessons = await _rafiqUnitOfWork.Repository<Lesson>().GetCountWithSpecAsync(lessonSpec);

            var courseProgress = new StudentCourseProgressResponse()
            {
                CourseId = course.Id,
                StudentId = studentId,
                TotalLessons = totalLessons,
                TotalLessonCompleted = completedLessons,
            };

            return new ServiceResult<StudentCourseProgressResponse>() { Succeeded = true, Data = courseProgress }; 

        }
        #endregion

        #region Coures Reviews
        public async Task<ServiceResult<CourseReviewResponse>> AddCourseReviewAsync(CourseReviewModel model)
        {
            var course = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdAsync(model.OnlineCourseId);

            if (course is null)
                return new ServiceResult<CourseReviewResponse>() { Succeeded = false, Message = "Course is not found!" };

            if (course.OnlineCourseStatus == OnlineCourseStatus.NotAvailable)
                return new ServiceResult<CourseReviewResponse>() { Succeeded = false, Message = "Course is not available now." };

            var existingReviewSpec = new CourseReviewSpecification(model.StudentId, model.OnlineCourseId);

            var existingReview = await _rafiqUnitOfWork.Repository<CourseReview>().GetByIdWithSpecAsync(existingReviewSpec);

            if (existingReview is not null && existingReview.ReviewStatus == ReviewStatus.Published)
                return new ServiceResult<CourseReviewResponse>() { Succeeded = false, Message = "You have already reviewed this course." };

            var existingEnrollmentSpec = new OnlineEnrollmentSpecifications(model.StudentId, model.OnlineCourseId);

            var existingEnrollment = await _rafiqUnitOfWork.Repository<Enrollment>().GetByIdWithSpecAsync(existingEnrollmentSpec);

            if (existingEnrollment is null || existingEnrollment.EnrollmentStatus != EnrollmentStatus.Active)
                return new ServiceResult<CourseReviewResponse>() { Succeeded = false, Message = "Not Allow To Rate!" };


            var courseReview = new CourseReview()
            {
                OnlineCourseId = model.OnlineCourseId,
                StudentId = model.StudentId,
                Comment = model.Comment,
                Rating = model.Rating,
            };

            await _rafiqUnitOfWork.Repository<CourseReview>().AddAsync(courseReview);
            await _rafiqUnitOfWork.CompleteAsync();

            var user = await _userManager.FindByIdAsync(model.StudentId);

            var courseReviewResponse = new CourseReviewResponse()
            {
                Id = courseReview.Id,
                StudentUserName = user.UserName,
                OnlineCourseTitle = course.Title,
                Comment = courseReview.Comment,
                Rating = courseReview.Rating,
                CreatedAt = courseReview.CreatedAt,
            };

            return new ServiceResult<CourseReviewResponse>() { Succeeded = true, Message = "Your Review Is Submitted Now :)", Data = courseReviewResponse };
        }

        public async Task<ServiceResult<CourseReviewResponse>> UpdateCourseReviewAsync(UpdateCourseReviewModel model)
        {
            var review = await _rafiqUnitOfWork.Repository<CourseReview>().GetByIdAsync(model.ReviewId);

            if (review is null || review.ReviewStatus == ReviewStatus.Hidden)
                return new ServiceResult<CourseReviewResponse>() { Succeeded = false, Message = "Review is not found!" };

            var course = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdAsync(review.OnlineCourseId);

            if (course.OnlineCourseStatus == OnlineCourseStatus.NotAvailable)
                return new ServiceResult<CourseReviewResponse>() { Succeeded = false, Message = "Course is not available now." };

            var existingEnrollmentSpec = new OnlineEnrollmentSpecifications(model.StudentId, review.OnlineCourseId);

            var existingEnrollment = await _rafiqUnitOfWork.Repository<Enrollment>().GetByIdWithSpecAsync(existingEnrollmentSpec);

            if (existingEnrollment.EnrollmentStatus != EnrollmentStatus.Active)
                return new ServiceResult<CourseReviewResponse>() { Succeeded = false, Message = "Not Allow To Rate!" };


            review.Comment = model.Comment;
            review.Rating = model.Rating;

            await _rafiqUnitOfWork.CompleteAsync();

            var user = await _userManager.FindByIdAsync(model.StudentId);

            var courseReviewResponse = new CourseReviewResponse()
            {
                Id = review.Id,
                StudentUserName = user.UserName,
                OnlineCourseTitle = course.Title,
                Comment = review.Comment,
                Rating = review.Rating,
                UpdatedAt = DateTime.Now,
            };

            return new ServiceResult<CourseReviewResponse>() { Succeeded = true, Message = "Your Review Is Submitted Now :)", Data = courseReviewResponse };
        }

        public async Task<ServiceResult<bool>> DeleteCourseReviewAsync(int id, string studentId)
        {
            var review = await _rafiqUnitOfWork.Repository<CourseReview>().GetByIdAsync(id);

            if (review is null || review.ReviewStatus == ReviewStatus.Hidden)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Review is not found!" };


            if (review.StudentId != studentId)
            {
                var isAdmin = await _userManager.IsInRoleAsync(await _userManager.FindByIdAsync(studentId), "Admin");

                if (!isAdmin)
                    return new ServiceResult<bool>() { Succeeded = false, Message = "You are not the owner of this review!" };
            }

            review.ReviewStatus = ReviewStatus.Hidden;

            await _rafiqUnitOfWork.CompleteAsync();

            return new ServiceResult<bool>() { Succeeded = true, Message = "Review deleted successfully!" };
        }

        public async Task<ServiceResult<IEnumerable<CourseReviewResponse>>> GetAllCourseReviewsAsync(int onlineCourseId)
        {
            var course = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdAsync(onlineCourseId);

            if (course is null)
                return new ServiceResult<IEnumerable<CourseReviewResponse>>() { Succeeded = false, Message = "Course is not found!" };

            var spec = new CourseReviewSpecification(onlineCourseId);

            var reviews = await _rafiqUnitOfWork.Repository<CourseReview>().GetAllWithSpecAsync(spec);

            if (!reviews.Any())
                return new ServiceResult<IEnumerable<CourseReviewResponse>>() { Succeeded = false, Message = "No reviews found." };

            var ids = reviews.Select(r => r.StudentId).ToHashSet();

            var users = await _userManager.Users.Where(u => ids.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

            var courseReviewResponses = reviews.OrderByDescending(r => r.CreatedAt).Select(review =>
                {
                    users.TryGetValue(review.StudentId, out var user);

                    return new CourseReviewResponse
                    {
                        Id = review.Id,
                        StudentUserName = user.UserName,
                        OnlineCourseTitle = course.Title,
                        Comment = review.Comment,
                        Rating = review.Rating,
                        CreatedAt = review.CreatedAt,
                        UpdatedAt = review.UpdatedAt
                    };
                }).ToList();

            return new ServiceResult<IEnumerable<CourseReviewResponse>>() { Succeeded = true, Data = courseReviewResponses };
        }
        #endregion
    }
}
