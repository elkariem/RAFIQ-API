using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Payment.Data
{
    public class PaymobOptions
    {
        public string BaseUrl { get; set; }
        public string SecretKey { get; set; }
        public string PublicKey { get; set; }
        public string HmacSecret { get; set; }
        public int CardIntegrationId { get; set; }
        public int WalletIntegrationId { get; set; }
        public int FawryIntegrationId { get; set; }

        public string NotificationUrl { get; set; }
        public string? RedirectionUrl { get; set; }
    }
}
