using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Payment
{
    public class InitiatePaymentResponse
    {
        public int PaymentId { get; set; }
        public int PaymentAttemptId { get; set; }
        public string CheckoutUrl { get; set; }
    }
}
