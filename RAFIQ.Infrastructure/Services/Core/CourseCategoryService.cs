using AutoMapper;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Application;
using RAFIQ.Application.DTOs.Course;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Application.Services.Core;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.InstructorModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Services.Core
{
    public class CourseCategoryService : ICourseCategoryService
    {
        private readonly IUnitOfWork _rafiqUnitOfWork;
        private readonly IMapper _mapper;

        public CourseCategoryService(IUnitOfWork rafiqUnitOfWork, IMapper mapper)
        {
            _rafiqUnitOfWork = rafiqUnitOfWork;
            _mapper = mapper;
        }
        public async Task<ServiceResult<IEnumerable<CourseCategoryResponse>>> GetAllCourseCategoryAsync()
        {
            var spec = new CourseCategorySpecification();

            var categories = await _rafiqUnitOfWork.Repository<CourseCategory>().GetAllWithSpecAsync(spec);

            return new ServiceResult<IEnumerable<CourseCategoryResponse>>() { Succeeded = true, Data = _mapper.Map<IEnumerable<CourseCategory>, IEnumerable<CourseCategoryResponse>>(categories) };
        }
    }
}
