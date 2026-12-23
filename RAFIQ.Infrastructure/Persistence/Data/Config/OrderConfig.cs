using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Entities.PaymentModule;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Persistence.Data.Config
{
    public class OrderConfig : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(order => order.StudentId);

            builder.HasOne<OnlineCourse>()
                .WithMany()
                .HasForeignKey(order => order.CourseId);

            builder.HasOne<Batch>()
                .WithMany()
                .HasForeignKey(order => order.BatchId);

            builder.Property(order => order.Amount)
            .HasColumnType("decimal(18,2)");

            builder.Property(order => order.OrderStatus)
             .HasConversion(
                Status => Status.ToString(),             // Enum -> String (Save to DB)
                Value => Enum.Parse<OrderStatus>(Value)  // String -> Enum (Read from DB)
             );
        }
    }
}
