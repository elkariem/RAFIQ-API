using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services.Identity
{
    public interface IAuthService
    {
        Task<ServiceResult<RegisterResponse>> RegisterAsync(RegisterDTO model);
        Task<ServiceResult<LoginResponse>> LoginAsync(LoginDTO model);
        Task<ServiceResult<bool>> ConfirmEmailAsync(ConfirmEmailDTO model);
        Task<ServiceResult<bool>> ResendConfirmationEmailAsync(string email);
        Task<ServiceResult<bool>> ForgotPasswordAsync(string email);
        Task<ServiceResult<bool>> ResetPasswordAsync(ResetPasswordDTO model);
        Task<bool> CheckEmailExists(string email);
        Task<bool> CheckPhoneNumberExists(string phoneNumber);
        //Task<ServiceResult<UserResponse>> LogoutAsync();
    }
}
