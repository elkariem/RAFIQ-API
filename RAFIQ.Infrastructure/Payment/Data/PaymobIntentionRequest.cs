using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Payment.Data
{
    public class PaymobIntentionRequest
    {
        [JsonPropertyName("amount")]
        public long Amount { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("payment_methods")]
        public List<int> PaymentMethods { get; set; }

        [JsonPropertyName("items")]
        public List<PaymobItemRequest> Items { get; set; }

        [JsonPropertyName("billing_data")]
        public PaymobBillingData BillingData { get; set; }

        [JsonPropertyName("special_reference")]
        public string SpecialReference { get; set; }

        [JsonPropertyName("notification_url")]
        public string NotificationUrl { get; set; }

        [JsonPropertyName("redirection_url")]
        public string? RedirectionUrl { get; set; }
    }
}
