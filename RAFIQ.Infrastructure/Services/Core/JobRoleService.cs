using AutoMapper;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Application;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Application.Persistence.Specifications.InstructorApplicationSpecs;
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
    public class JobRoleService : IJobRoleService
    {
        private readonly IUnitOfWork _rafiqUnitOfWork;
        private readonly IMapper _mapper;

        public JobRoleService(IUnitOfWork rafiqUnitOfWork, IMapper mapper)
        {
            _rafiqUnitOfWork = rafiqUnitOfWork;
            _mapper = mapper;
        }
        public async Task<ServiceResult<IEnumerable<JobRoleResponse>>> GetAllJobRolesAsync()
        {
            var spec = new JobRoleSpecification();

            var jobRoles = await _rafiqUnitOfWork.Repository<JobRole>().GetAllWithSpecAsync(spec);

            return new ServiceResult<IEnumerable<JobRoleResponse>>() { Succeeded = true, Data = _mapper.Map<IEnumerable<JobRole>, IEnumerable<JobRoleResponse>>(jobRoles) };
        }
    }
}
