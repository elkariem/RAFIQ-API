using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.APIs.Errors;
using RAFIQ.Application.DTOs.Auth;
using RAFIQ.Application.Services.Identity;

namespace RAFIQ.APIs.Controllers
{
    public class AccountController : ApisControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IEmailService _emailService;

        public AccountController(IAuthService authService, IEmailService emailService)
        {
            _authService = authService;
            _emailService = emailService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<RegisterResponse>> Register(RegisterDTO model)
        {
            var result = await _authService.RegisterAsync(model);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login(LoginDTO model)
        {
            var result = await _authService.LoginAsync(model);

            if(!result.Succeeded)
                return Unauthorized(new ApiResponse(401, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("confirm-email")]
        public async Task<ActionResult<string>> ConfirmEmail([FromQuery] ConfirmEmailDTO model)
        {
            var result = await _authService.ConfirmEmailAsync(model);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Message);
        }

        [HttpPost("resend-confirmation-email")]
        public async Task<ActionResult<string>> ResendConfirmationEmail(string email)
        {
            var result = await _authService.ResendConfirmationEmailAsync(email);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Message);
        }

        [HttpPost("forgot-password")]
        public async Task<ActionResult<string>> ForgotPassword(string email)
        {
            var result = await _authService.ForgotPasswordAsync(email);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Message);
        }

        [HttpPost("reset-password")]
        public async Task<ActionResult<string>> ResetPassword(ResetPasswordDTO model)
        {
            var result = await _authService.ResetPasswordAsync(model);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Message);
        }

        [HttpGet("email-exists")]
        public async Task<ActionResult<bool>> EmailExists(string email)
        {
            var isExist = await _authService.CheckEmailExists(email);

            return isExist;
        }

        [HttpGet("phoneNumber-exists")]
        public async Task<ActionResult<bool>> PhoneNumberExists(string phoneNumber)
        {
            var isExist = await _authService.CheckPhoneNumberExists(phoneNumber);

            return isExist;
        }

    }
}
