using Microsoft.Extensions.Options;
using RAFIQ.Application.DTOs.Payment;
using RAFIQ.Application.Services.Payment;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Payment.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Payment
{
    public class PaymobGateway : IPaymentGateway
    {
        private readonly HttpClient _httpClient;
        private readonly IOptions<PaymobOptions> _options;

        public PaymobGateway(IHttpClientFactory factory, IOptions<PaymobOptions> options)
        {
            _httpClient = factory.CreateClient("Paymob");
            _options = options;
        }
        public async Task<PaymentGatewayResponse> InitiatePaymentAsync(PaymentGatewayModel model)
        {
            // 1. Build Paymob Request
            var intentionRequest = BuildIntentionRequest(model);

            // 2. Create Payment Intention
            var intentionResponse = await CreateIntentionAsync(intentionRequest);

            // 3. Validate Paymob Response
            if (string.IsNullOrWhiteSpace(intentionResponse.Id) ||
                string.IsNullOrWhiteSpace(intentionResponse.ClientSecret))
            {
                throw new InvalidOperationException(
                    "Paymob returned an invalid intention response.");
            }

            // 4. Build Checkout URL
            var checkoutUrl = BuildCheckoutUrl(intentionResponse.ClientSecret);

            // 5. Return Gateway Response
            return new PaymentGatewayResponse
            {
                ProviderReference = intentionResponse.Id,
                CheckoutUrl = checkoutUrl,
                ProviderOrderId = intentionResponse.IntentionOrderId
            };
        }

        private async Task<PaymobIntentionResponse> CreateIntentionAsync(PaymobIntentionRequest model)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "v1/intention/");

            request.Headers.Authorization = new AuthenticationHeaderValue("Token", _options.Value.SecretKey);

            request.Content = JsonContent.Create(model);

            using var response = await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<PaymobIntentionResponse>();

            return result ?? throw new InvalidOperationException("Paymob returned an empty response.");
        }

        private string BuildCheckoutUrl(string clientSecret)
        {
            var baseUrl = _options.Value.BaseUrl.TrimEnd('/');

            var publicKey = Uri.EscapeDataString(_options.Value.PublicKey);

            var encodedClientSecret = Uri.EscapeDataString(clientSecret);

            return $"{baseUrl}/unifiedcheckout/?publicKey={publicKey}&clientSecret={encodedClientSecret}";
        }

        private PaymobIntentionRequest BuildIntentionRequest(PaymentGatewayModel model)
        {
            var amountInMinorUnits = ConvertToMinorUnits(model.Amount);

            return new PaymobIntentionRequest
            {
                Amount = amountInMinorUnits,

                Currency = model.Currency,

                PaymentMethods = new List<int>{ GetIntegrationId(model.PaymentMethod) },

                Items = new List<PaymobItemRequest>()
                {
                    new PaymobItemRequest
                    {
                        Name = model.ItemName,
                        Description = model.ItemDescription,
                        Amount = amountInMinorUnits,
                        Quantity = 1
                    }
                },

                BillingData = BuildBillingData(model),

                SpecialReference = model.OrderReference,

                NotificationUrl = _options.Value.NotificationUrl,

                RedirectionUrl = model.PaymentMethod == PaymentMethod.Fawry ? null : _options.Value.RedirectionUrl
            };
        }
        private static PaymobBillingData BuildBillingData(PaymentGatewayModel model)
        {
            return new PaymobBillingData()
            {
                FirstName = model.CustomerFirstName,
                LastName = model.CustomerLastName,
                Email = model.CustomerEmail,
                PhoneNumber = model.CustomerPhoneNumber,

                Apartment = "NA",
                Floor = "NA",
                Street = "NA",
                Building = "NA",
                City = "NA",
                State = "NA",
                Country = "EGY"
            };
        }
        private int GetIntegrationId(PaymentMethod paymentMethod)
        {
            return paymentMethod switch
            {
                PaymentMethod.Card => _options.Value.CardIntegrationId,

                PaymentMethod.Wallet => _options.Value.WalletIntegrationId,

                PaymentMethod.Fawry => _options.Value.FawryIntegrationId,

                _ => throw new ArgumentOutOfRangeException(
                    nameof(paymentMethod),
                    paymentMethod,
                    "Unsupported payment method.")
            };
        }

        private static long ConvertToMinorUnits(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(amount),
                    "Amount must be greater than zero.");

            if (amount != decimal.Round(amount, 2))
                throw new ArgumentException(
                    "Amount cannot have more than two decimal places.",
                    nameof(amount));

            return checked((long)(amount * 100m));
        }
    }
}
