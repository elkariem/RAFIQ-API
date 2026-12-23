using RAFIQ.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services.Payment
{
    public interface IPaymentWebhookService
    {
        Task<ServiceResult<bool>> ProcessTransactionAsync(JsonElement transaction, string receivedHmac);
    }
}
