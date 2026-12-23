using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Entities.StudentModule;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Persistence.Data.Config
{
    public class CourseReviewConfig : IEntityTypeConfiguration<CourseReview>
    {
        public void Configure(EntityTypeBuilder<CourseReview> builder)
        {
            builder.HasOne<AppUser>()
             .WithMany()
             .HasForeignKey(stId => stId.StudentId);

            builder.HasOne<OnlineCourse>()
                .WithMany()
                .HasForeignKey(onlineCrs => onlineCrs.OnlineCourseId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(review => review.ReviewStatus)
             .HasConversion(
                Status => Status.ToString(),             // Enum -> String (Save to DB)
                Value => Enum.Parse<ReviewStatus>(Value)  // String -> Enum (Read from DB)
             );
        }
    }
}
