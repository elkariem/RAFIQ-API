using RAFIQ.Application.DTOs.Dashboards;
using RAFIQ.Application.DTOs.NewFolder;
using RAFIQ.Application.DTOs.Profiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services.Core
{
    public interface IDashboardService
    {
        Task<AdminDashboard?> GetAdminDashboardAsync(string userId);
        Task<InstructorDashboard?> GetInstructorDashboardAsync(string userId);
        Task<StudentDashboard?> GetStudentDashboardAsync(string userId);
    }
}
