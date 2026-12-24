using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RAFIQ.Application.DTOs.Course.Batch;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Dashboards;
using RAFIQ.Application.DTOs.Instructor;
using RAFIQ.Application.DTOs.NewFolder;
using RAFIQ.Application.DTOs.Profiles;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Application.Persistence.Specifications.Batch;
using RAFIQ.Application.Persistence.Specifications.BatchSpecs;
using RAFIQ.Application.Persistence.Specifications.InstructorApplicationSpecs;
using RAFIQ.Application.Persistence.Specifications.Online;
using RAFIQ.Application.Services.Core;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Entities.InstructorModule;
using RAFIQ.Domain.Entities.StudentModule;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Identity;

namespace RAFIQ.Infrastructure.Services.Core
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _rafiqUnitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;

        public DashboardService(IUnitOfWork rafiqUnitOfWork, IMapper mapper, UserManager<AppUser> userManager)
        {
            _rafiqUnitOfWork = rafiqUnitOfWork;
            _mapper = mapper;
            _userManager = userManager;
        }
        public async Task<AdminDashboard?> GetAdminDashboardAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return null;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return null;

            var spec = new InstructorApplicationSpecifications(ApplicationStauts.Pending);

            var applicationsPending = await _rafiqUnitOfWork.Repository<InstructorApplication>().GetCountWithSpecAsync(spec);

            var onlineSpec = new OnlineEnrollmentSpecifications();

            var onlineEnrollments = await _rafiqUnitOfWork.Repository<Enrollment>().GetCountWithSpecAsync(onlineSpec);

            var batchSpec = new BatchEnrollmentSpecifications();

            var batchEnrollments = await _rafiqUnitOfWork.Repository<Enrollment>().GetCountWithSpecAsync(batchSpec);

            var students = await _userManager.GetUsersInRoleAsync("Student");

            var instructors = await _userManager.GetUsersInRoleAsync("Instructor");

            var dashboard = new AdminDashboard
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                TotalPendingApplication = applicationsPending,
                TotalOnlineEnrollment = onlineEnrollments,
                TotalBatchEnrollment = batchEnrollments,
                TotalStudents = students.Count,
                TotalInstructors = instructors.Count,
            };

            return dashboard;
        }

        public async Task<InstructorDashboard?> GetInstructorDashboardAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return null;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return null;

            var courseSpec = new OnlineCourseWithRelatedDataSpecifications(userId);

            var courses = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetAllWithSpecAsync(courseSpec);

            var coursesIds = courses.Select(crs => (int?)crs.Id).ToList();

            var onlineEnrollSpec = new OnlineEnrollmentSpecifications(coursesIds);

            var onlineEnrollments = await _rafiqUnitOfWork.Repository<Enrollment>().GetCountWithSpecAsync(onlineEnrollSpec);

            var batchSpec = new BatchWithRelatedDataSpecification(userId);

            var batches = await _rafiqUnitOfWork.Repository<Batch>().GetAllWithSpecAsync(batchSpec);

            var batchesIds = batches.Select(batch => (int?)batch.Id).ToList();

            var batchEnrollSpec = new BatchEnrollmentSpecifications(batchesIds);

            var batchEnrollments = await _rafiqUnitOfWork.Repository<Enrollment>().GetCountWithSpecAsync(batchEnrollSpec);

            var instructorDashboard = new InstructorDashboard()
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                TotalCourses = courses.Count(),
                TotalBatches = batches.Count(),
                TotalOnlineEnrollment = onlineEnrollments,
                TotalBatchEnrollment = batchEnrollments,
                MyCourses = _mapper.Map<IEnumerable<OnlineCourse>, IEnumerable<OnlineCourseResponse>>(courses),
                MyBatches = _mapper.Map<IEnumerable<Batch>, IEnumerable<BatchResponse>>(batches),
            };

            return instructorDashboard;
        }

        public async Task<StudentDashboard?> GetStudentDashboardAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return null;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return null;

            var onlineEnrollSpec = new OnlineEnrollmentSpecifications(userId);

            var onlineEnrollments = await _rafiqUnitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(onlineEnrollSpec);
           
            var crsIds = onlineEnrollments.Select(crs => crs.CourseId).ToList();

            var courseSpec = new OnlineCourseWithRelatedDataSpecifications(crsIds);

            var courses = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetAllWithSpecAsync(courseSpec);


            var enrollSpec = new BatchEnrollmentSpecifications(userId);

            var batchEnrollments = await _rafiqUnitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(enrollSpec);

            var batchesIds = batchEnrollments.Select(batch => batch.BatchId).ToList();

            var batchSpec = new BatchWithRelatedDataSpecification(batchesIds);

            var batches = await _rafiqUnitOfWork.Repository<Batch>().GetAllWithSpecAsync(batchSpec);

            var studentDashboard = new StudentDashboard()
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                TotalOnlineEnrollment = onlineEnrollments.Count(),
                TotalBatchEnrollment = batchEnrollments.Count(),
                MyCourses = _mapper.Map<IEnumerable<OnlineCourse>, IEnumerable<OnlineCourseResponse>>(courses),
                MyBatches = _mapper.Map<IEnumerable<Batch>, IEnumerable<BatchResponse>>(batches),
            };

            return studentDashboard;
        }


    }
}
