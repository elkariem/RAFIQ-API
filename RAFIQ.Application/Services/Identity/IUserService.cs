using RAFIQ.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services.Identity
{
    public interface IUserService
    {
        IQueryable<UserResponse> Users { get; }

        Task<UserResponse?> FindByIdAsync(string userId);

        Task<IList<string>> GetRolesAsync(string userId);

        Task<bool> IsInRoleAsync(string userId, string role);

        Task<bool> AddToRoleAsync(string userId, string role);
    }
}
