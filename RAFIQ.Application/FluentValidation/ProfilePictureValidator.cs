using FluentValidation;
using RAFIQ.Application.DTOs.Course;
using RAFIQ.Application.DTOs.Profile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.FluentValidation
{
    public class ProfilePictureValidator : AbstractValidator<ProfilePictureSnapshot>
    {
        private static readonly string[] AllowedExtensions =
        {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
        };

        public ProfilePictureValidator()
        {

            RuleFor(profilePicture => profilePicture.Name)
                .Must(profilePictureName => AllowedExtensions.Contains(Path.GetExtension(profilePictureName).ToLowerInvariant()))
                .WithMessage("Only JPG, JPEG, PNG, and WEBP images are allowed.");

            RuleFor(profilePicture => profilePicture.Length)
                .GreaterThan(0)
                .LessThanOrEqualTo(5 * 1024 * 1024)
                .WithMessage("Image size must not exceed 5 MB.");
        }
    }
}
