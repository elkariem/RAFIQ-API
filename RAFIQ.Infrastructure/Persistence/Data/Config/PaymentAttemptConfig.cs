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
    public class PaymentAttemptConfig : IEntityTypeConfiguration<PaymentAttempt>
    {
        public void Configure(EntityTypeBuilder<PaymentAttempt> builder)
        {
            builder.HasOne<Domain.Entities.PaymentModule.Payment>()
                .WithMany(payment => payment.PaymentAttempts)
                .HasForeignKey(attempt => attempt.PaymentId);

            builder.Property(attempt => attempt.PaymobIntentionId)
                .HasMaxLength(100);

            builder.Property(attempt => attempt.PaymobTransactionId)
                .HasMaxLength(100);

            builder.Property(attempt => attempt.CheckoutUrl)
                .HasMaxLength(2000);

            builder.Property(attempt => attempt.FailureReason)
                .HasMaxLength(500);

            builder.Property(attempt => attempt.Status)
           .HasConversion(
              Status => Status.ToString(),             // Enum -> String (Save to DB)
              Value => Enum.Parse<PaymentAttemptStatus>(Value)  // String -> Enum (Read from DB)
           );

            builder.Property(attempt => attempt.PaymentMethod)
           .HasConversion(
              Status => Status.ToString(),             // Enum -> String (Save to DB)
              Value => Enum.Parse<PaymentMethod>(Value)  // String -> Enum (Read from DB)
           );
        }
    }
}
