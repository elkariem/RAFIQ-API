using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Entities.PaymentModule
{
    public class Payment : BaseEntity
    {
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? PaidAt { get; set; }
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        public int OrderId { get; set; }
        public ICollection<PaymentAttempt> PaymentAttempts { get; set; } = new HashSet<PaymentAttempt>();

    }
}
