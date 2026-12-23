using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.DTOs.Payment
{
    public class PaymentGatewayResponse
    {
        public string ProviderReference { get; set; }
        public long ProviderOrderId { get; set; }
        public string CheckoutUrl { get; set; }
    }
}
