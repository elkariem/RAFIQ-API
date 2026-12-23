using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services.Core
{
    public interface IJobRoleService
    {
        Task<ServiceResult<IEnumerable<JobRoleResponse>>> GetAllJobRolesAsync();
    }
}
