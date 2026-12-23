using Microsoft.Extensions.Options;
using RAFIQ.Application.Services.Payment;
using RAFIQ.Infrastructure.Payment.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Payment
{
    public class PaymobHmacService : IPaymentHmacService
    {
        private readonly PaymobOptions _options;

        public PaymobHmacService(IOptions<PaymobOptions> options)
        {
            _options = options.Value;
        }

        public bool VerifyTransactionHmac(JsonElement transaction, string receivedHmac)
        {
            if (string.IsNullOrWhiteSpace(_options.HmacSecret) || string.IsNullOrWhiteSpace(receivedHmac))
                return false;

            try
            {
                var order = transaction.GetProperty("order");
                var sourceData = transaction.GetProperty("source_data");

                string[] values =
                {
                GetValue(transaction, "amount_cents"),
                GetValue(transaction, "created_at"),
                GetValue(transaction, "currency"),
                GetValue(transaction, "error_occured"),
                GetValue(transaction, "has_parent_transaction"),
                GetValue(transaction, "id"),
                GetValue(transaction, "integration_id"),
                GetValue(transaction, "is_3d_secure"),
                GetValue(transaction, "is_auth"),
                GetValue(transaction, "is_capture"),
                GetValue(transaction, "is_refunded"),
                GetValue(transaction, "is_standalone_payment"),
                GetValue(transaction, "is_voided"),
                GetValue(order, "id"),
                GetValue(transaction, "owner"),
                GetValue(transaction, "pending"),
                GetValue(sourceData, "pan"),
                GetValue(sourceData, "sub_type"),
                GetValue(sourceData, "type"),
                GetValue(transaction, "success")
            };

                var data = string.Concat(values);

                using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(_options.HmacSecret));

                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));

                var receivedHash = Convert.FromHexString(receivedHmac);

                return CryptographicOperations.FixedTimeEquals(computedHash, receivedHash);
            }
            catch (Exception ex) when (
                ex is FormatException ||
                ex is InvalidOperationException ||
                ex is KeyNotFoundException)
            {
                return false;
            }
        }

        private static string GetValue(JsonElement element, string propertyName)
        {
            var value = element.GetProperty(propertyName);

            return value.ValueKind switch
            {
                JsonValueKind.String => value.GetString() ?? string.Empty,
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                JsonValueKind.Number => value.GetRawText(),
                JsonValueKind.Null => string.Empty,
                _ => throw new InvalidOperationException(
                    $"Invalid HMAC field: {propertyName}")
            };
        }
    }
}
