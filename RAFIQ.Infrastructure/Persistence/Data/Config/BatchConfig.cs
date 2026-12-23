using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Persistence.Data.Config
{
    public class BatchConfig : IEntityTypeConfiguration<Batch>
    {
        public void Configure(EntityTypeBuilder<Batch> builder)
        {
            builder.HasOne<CourseCategory>()
               .WithMany(category => category.Batches)
               .HasForeignKey(batch => batch.CourseCategoryId);

            builder.HasMany(batch => batch.BatchSchedules)
                .WithOne(batch => batch.Batch)
                .HasForeignKey(batchSchedule => batchSchedule.BatchId);

            builder.HasOne<AppUser>()
                .WithOne()
                .HasForeignKey<Batch>(batch => batch.InstructorId);

            builder.OwnsOne(batch => batch.LocationSnapShot);

            builder.Property(batch => batch.Price)
                .HasColumnType("decimal(18,2)");

            builder.Property(batch => batch.BatchStatus)
             .HasConversion(
                Status => Status.ToString(),             // Enum -> String (Save to DB)
                Value => Enum.Parse<BatchStatus>(Value)  // String -> Enum (Read from DB)
             );

            builder.Property(batch => batch.CourseType)
             .HasConversion(
                Status => Status.ToString(),             // Enum -> String (Save to DB)
                Value => Enum.Parse<CourseType>(Value)  // String -> Enum (Read from DB)
             );
        }
    }
}
