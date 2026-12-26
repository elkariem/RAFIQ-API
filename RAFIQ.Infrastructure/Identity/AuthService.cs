using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Auth;
using RAFIQ.Application.DTOs.Profile;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Application.Persistence.Specifications.Profile;
using RAFIQ.Application.Services.Core;
using RAFIQ.Application.Services.Identity;
using RAFIQ.Domain.Entities.StudentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Identity
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _jwtTokenService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly IProfileService _profileService;
        private readonly IUnitOfWork _rafiqUnitOfWork;

        public AuthService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, ITokenService jwtTokenService, IEmailService emailService, IConfiguration configuration, IProfileService profileService, IUnitOfWork rafiqUnitOfWork)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenService = jwtTokenService;
            _emailService = emailService;
            _configuration = configuration;
            _profileService = profileService;
            _rafiqUnitOfWork = rafiqUnitOfWork;
        }
        public async Task<ServiceResult<RegisterResponse>> RegisterAsync(RegisterDTO model)
        {

            var isExistEmail = await CheckEmailExists(model.Email);

            if (isExistEmail)
                return new ServiceResult<RegisterResponse>() { Succeeded = false, Message = "User already exists" };

            var isExistingPhoneNumber = await CheckPhoneNumberExists(model.PhoneNumber);

            if (isExistingPhoneNumber)
                return new ServiceResult<RegisterResponse>() { Succeeded = false, Message = "PhoneNumber already exists" };

            var newUser = new AppUser()
            {
                UserName = model.UserName.Replace(" ", "_"),
                Email = model.Email,
                PhoneNumber = model.PhoneNumber
            };

            var result = await _userManager.CreateAsync(newUser, model.Password);

            if (!result.Succeeded)
                return new ServiceResult<RegisterResponse>() { Succeeded = false, Message = "User creation failed" };

            var roleResult = await _userManager.AddToRoleAsync(newUser, "Student");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(newUser);
                return new ServiceResult<RegisterResponse>() { Succeeded = false, Message = "User creation failed" };
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(newUser);

            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var frontendBaseUrl = (_configuration["FrontendBaseUrl"] ?? _configuration["ApiBaseUrl"] ?? string.Empty).TrimEnd('/') + "/";
            var confirmationLink =
                $"{frontendBaseUrl}confirm-email" +
                $"?userId={Uri.EscapeDataString(newUser.Id)}" +
                $"&token={Uri.EscapeDataString(encodedToken)}";

            var emailBody = GetEmailConfirmationBody(confirmationLink);

            await _emailService.SendEmailAsync(newUser.Email, "Confirm Your Email", emailBody);


            var userModel = new UserModel()
            {
                UserId = newUser.Id,
                UserName = newUser.UserName,
                Email = newUser.Email,
                PhoneNumber = newUser.PhoneNumber
            };


            var registerResponse = new RegisterResponse()
            {
                UserName = newUser.UserName,
                Email = newUser.Email,
            };

            return new ServiceResult<RegisterResponse>() { Succeeded = true, Message = "User created successfully", Data = registerResponse };
        }

        public async Task<ServiceResult<LoginResponse>> LoginAsync(LoginDTO model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null)
                return new ServiceResult<LoginResponse>() { Succeeded = false, Message = "Email or Password Invalid" };

            var signInResult = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);

            if (!signInResult.Succeeded)
                return new ServiceResult<LoginResponse>() { Succeeded = false, Message = "Email or Password Invalid" };

            if (!user.EmailConfirmed)
                return new ServiceResult<LoginResponse>() { Succeeded = false, Message = "Email is not confirmed" };

            var userModel = new UserModel()
            {
                UserId = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber
            };

            var userResponse = new LoginResponse()
            {
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Token = await _jwtTokenService.CreateTokenAsync(userModel)
            };

            var spec = new StudentProfileSpecification(user.Id);

            var profile = await _rafiqUnitOfWork.Repository<StudentProfile>().GetByIdWithSpecAsync(spec);

            if (profile is null && !await _userManager.IsInRoleAsync(user, "Admin"))
            {
                await _profileService.CreateProfileAsync(new CreateStudentProfileModel
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Role = "Student",
                });
            }

            return new ServiceResult<LoginResponse>() { Succeeded = true, Message = "Login successfully", Data = userResponse };
        }

        public async Task<ServiceResult<bool>> ConfirmEmailAsync(ConfirmEmailDTO model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user is null)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid confirmation request" };

            if (user.EmailConfirmed)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Email is already confirmed" };

            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token));

            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

            if (!result.Succeeded)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid or expired confirmation token" };

            return new ServiceResult<bool>() { Succeeded = true, Message = "Email confirmed successfully", Data = true };
        }

        public async Task<ServiceResult<bool>> ResendConfirmationEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null || user.EmailConfirmed)
                return new ServiceResult<bool>() { Succeeded = false, Message = "If the account exists and is not confirmed, a confirmation email will be sent." };

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var frontendBaseUrl = (_configuration["FrontendBaseUrl"] ?? _configuration["ApiBaseUrl"] ?? string.Empty).TrimEnd('/') + "/";
            var confirmationLink =
                $"{frontendBaseUrl}confirm-email" +
                $"?userId={Uri.EscapeDataString(user.Id)}" +
                $"&token={Uri.EscapeDataString(encodedToken)}";

            var emailBody = GetEmailConfirmationBody(confirmationLink);

            await _emailService.SendEmailAsync(user.Email, "Confirm Your Email", emailBody);

            return new ServiceResult<bool>() { Succeeded = true, Message = "If the account exists and is not confirmed, a confirmation email will be sent.", Data = true };
        }

        public async Task<ServiceResult<bool>> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null || !user.EmailConfirmed)
                return new ServiceResult<bool>() { Succeeded = true, Message = "If the account exists, a password reset email will be sent." };

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var frontendBaseUrl = (_configuration["FrontendBaseUrl"] ?? _configuration["ApiBaseUrl"] ?? string.Empty).TrimEnd('/') + "/";
            var resetLink =
                $"{frontendBaseUrl}reset-password" +
                $"?userId={Uri.EscapeDataString(user.Id)}" +
                $"&token={Uri.EscapeDataString(encodedToken)}";

            var emailBody = GetPasswordResetEmailBody(resetLink);

            await _emailService.SendEmailAsync(user.Email, "Reset Your Password", emailBody);

            return new ServiceResult<bool>() { Succeeded = true, Message = "If the account exists, a password reset email will be sent.", Data = true };
        }

        public async Task<ServiceResult<bool>> ResetPasswordAsync(ResetPasswordDTO model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user is null)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid password reset request" };

            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token));

            var result = await _userManager.ResetPasswordAsync(user, decodedToken, model.NewPassword);

            if (!result.Succeeded)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid or expired reset token" };

            return new ServiceResult<bool>() { Succeeded = true, Message = "Password reset successfully", Data = true };
        }

        public async Task<bool> CheckEmailExists(string email)
        {
            var isExist = await _userManager.Users.AnyAsync(user => user.Email == email);
            return isExist;
        }

        public async Task<bool> CheckPhoneNumberExists(string phoneNumber)
        {
            var isExist = await _userManager.Users.AnyAsync(user => user.PhoneNumber == phoneNumber);
            return isExist;
        }

        private string GetEmailConfirmationBody(string confirmationLink)
        {
            return $"""
        <html>
        <body>
            <h2>Welcome to Rafiq!</h2>

            <p>Thank you for registering.</p>

            <p>Please confirm your email by clicking the button below:</p>

            <a href="{confirmationLink}"
               style="
                   display:inline-block;
                   padding:12px 24px;
                   background-color:#2563eb;
                   color:white;
                   text-decoration:none;
                   border-radius:6px;">
                Confirm Email
            </a>

            <p>If you did not create an account, please ignore this email.</p>
        </body>
        </html>
        """;
        }
        private string GetPasswordResetEmailBody(string resetLink)
        {
            return $@"
        <h2>Reset Your Password</h2>
        <p>We received a request to reset your password.</p>
        <p>Click the link below to reset it:</p>
        <a href='{resetLink}'>Reset Password</a>
        <p>If you did not request a password reset, you can ignore this email.</p>
    ";
        }
    }
}
