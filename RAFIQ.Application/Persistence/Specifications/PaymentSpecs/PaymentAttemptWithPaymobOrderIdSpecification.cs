using RAFIQ.Domain.Entities.PaymentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.PaymentSpecs
{
    public class PaymentAttemptWithPaymobOrderIdSpecification : BaseSpecification<PaymentAttempt>
    {
        public PaymentAttemptWithPaymobOrderIdSpecification(long paymobOrderId) : base(attempt => attempt.PaymobOrderId == paymobOrderId)
        {
        }
    }

}
