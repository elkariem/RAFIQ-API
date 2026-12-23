using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Payment.Data
{
    public class PaymobIntentionResponse
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("client_secret")]
        public string ClientSecret { get; set; }

        [JsonPropertyName("intention_order_id")]
        public long IntentionOrderId { get; set; }
    }
}
