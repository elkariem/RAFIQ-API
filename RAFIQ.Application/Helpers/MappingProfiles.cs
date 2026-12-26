using AutoMapper;
using RAFIQ.Application.DTOs.Application;
using RAFIQ.Application.DTOs.Course;
using RAFIQ.Application.DTOs.Course.Batch;
using RAFIQ.Application.DTOs.Course.Lesson;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Course.Section;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.DTOs.Instructor;
using RAFIQ.Application.DTOs.Order;
using RAFIQ.Application.DTOs.Profile;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Entities.InstructorModule;
using RAFIQ.Domain.Entities.PaymentModule;
using RAFIQ.Domain.Entities.StudentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Helpers
{
    public class MappingProfiles : AutoMapper.Profile
    {
        public MappingProfiles()
        {
            CreateMap<CourseCategory, CourseCategoryResponse>();

            CreateMap<OnlineCourse, OnlineCourseResponse>()
                .ForMember(dest => dest.Thumbnail, opt => opt.MapFrom<OnlineCourseThumbnailUrlResolver>());

            CreateMap<Section, SectionResponse>();

            CreateMap<Lesson, LessonResponse>();

            CreateMap<Order, OnlineOrderResponse>();

            CreateMap<Enrollment, OnlineEnrollmentResponse>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.EnrollmentDate));

            CreateMap<Batch, BatchResponse>()
                .ForMember(dest => dest.Thumbnail, opt => opt.MapFrom<BatchThumbnailUrlResolver>())
                .ForMember(dest => dest.LocationName, opt => opt.MapFrom(src => src.LocationSnapShot.LocationName))
                .ForMember(dest => dest.GoogleMapsURL, opt => opt.MapFrom(src => src.LocationSnapShot.GoogleMapsURL));

            CreateMap<BatchSchedule, BatchScheduleResponse>();

            CreateMap<Order, BatchOrderResponse>();

            CreateMap<Enrollment, BatchEnrollmentResponse>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.EnrollmentDate));

            CreateMap<JobRole, JobRoleResponse>();

            CreateMap<InstructorApplication, ApplicationResponse>()
                .ForMember(dest => dest.ResumeURL, opt => opt.MapFrom(src => $"/api/v1/InstructorApplications/{src.Id}/resume"))
                .ForMember(dest => dest.JobRole, opt => opt.MapFrom(src => src.JobRole.Name))
                .ForMember(dest => dest.InstructorId, opt => opt.MapFrom(src => src.UserId));

            CreateMap<StudentProfile, StudentProfileResponse>()
                 .ForMember(dest => dest.ProfilePicture, opt => opt.MapFrom<ProfilePictureUrlResolver>());

            CreateMap<StudentLessonProgress, StudentLessonProgressResponse>();

          

        }
    }
}
