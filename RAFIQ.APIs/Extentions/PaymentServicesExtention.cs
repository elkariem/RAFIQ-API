using Microsoft.Extensions.Options;
using RAFIQ.Application.Services.Payment;
using RAFIQ.Infrastructure.Payment;
using RAFIQ.Infrastructure.Payment.Data;
using System.Net.Http.Headers;

namespace RAFIQ.APIs.Extentions
{
    public static class PaymentServicesExtention
    {
        public static IServiceCollection AddPaymentServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IPaymentWebhookService, PaymentWebhookService>();

            services.AddScoped<IPaymentHmacService, PaymobHmacService>();

            services.AddScoped<IPaymentService, PaymobPaymentService>();

            services.AddScoped<IPaymentGateway, PaymobGateway>();

            services.Configure<PaymobOptions>(configuration.GetSection("Paymob"));

            // Regiter HTTP Client for Paymob API
            services.AddHttpClient("Paymob", (serviceProvider, client) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<PaymobOptions>>().Value;

                client.BaseAddress = new Uri(options.BaseUrl);

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });

            return services;
        }
    }
}
