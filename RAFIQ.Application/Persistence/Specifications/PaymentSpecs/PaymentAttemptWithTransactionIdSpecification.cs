using RAFIQ.Domain.Entities.PaymentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications.PaymentSpecs
{

    public class PaymentAttemptWithTransactionIdSpecification : BaseSpecification<PaymentAttempt>
    {
        public PaymentAttemptWithTransactionIdSpecification(string transactionId) : base(x => x.PaymobTransactionId == transactionId)
        {
        }
    }

}
