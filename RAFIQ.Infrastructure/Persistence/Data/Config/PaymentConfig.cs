using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RAFIQ.Domain.Entities.PaymentModule;
using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Persistence.Data.Config
{
    public class PaymentConfig : IEntityTypeConfiguration<Domain.Entities.PaymentModule.Payment>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.PaymentModule.Payment> builder)
        {
            builder.HasOne<Order>()
                .WithOne()
                .HasForeignKey<Domain.Entities.PaymentModule.Payment>(payment => payment.OrderId);

            builder.Property(payment => payment.PaymentStatus)
            .HasConversion(
               Status => Status.ToString(),             // Enum -> String (Save to DB)
               Value => Enum.Parse<PaymentStatus>(Value)  // String -> Enum (Read from DB)
            );

        }
    }
}
