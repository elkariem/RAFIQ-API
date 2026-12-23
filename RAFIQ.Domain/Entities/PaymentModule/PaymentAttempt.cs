using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.PaymentModule
{
    public class PaymentAttempt : BaseEntity
    {
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentAttemptStatus Status { get; set; } = PaymentAttemptStatus.Pending;
        public string? PaymobIntentionId { get; set; }
        public string? PaymobTransactionId { get; set; }
        public long? PaymobOrderId { get; set; }
        public string? CheckoutUrl { get; set; }
        public string? FailureReason { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }

        public int PaymentId { get; set; }

    }
}
