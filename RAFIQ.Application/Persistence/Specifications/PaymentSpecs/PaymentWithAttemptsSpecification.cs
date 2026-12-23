using RAFIQ.Domain.Entities.PaymentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.PaymentSpecs
{
    public class PaymentWithAttemptsSpecification : BaseSpecification<Payment>
    {
        public PaymentWithAttemptsSpecification(int orderId) : base(payment => payment.OrderId == orderId)
        {
            AddInclude(payment => payment.PaymentAttempts);
        }
    }
}
