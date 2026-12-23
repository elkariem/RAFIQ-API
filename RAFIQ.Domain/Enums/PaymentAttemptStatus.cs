using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Domain.Enums
{
    public enum PaymentAttemptStatus
    {
        Pending,
        Succeeded,
        Failed,
        Cancelled,
        Unknown,
    }
}
