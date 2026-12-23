using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.APIs.Errors;
using RAFIQ.Application.DTOs.Payment;
using RAFIQ.Application.Services.Payment;
using RAFIQ.Infrastructure.Payment;
using System.Security.Claims;
using System.Text.Json;

namespace RAFIQ.APIs.Controllers
{
    public class PaymentController : ApisControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IPaymentWebhookService _paymentWebhookService;

        public PaymentController(IPaymentService paymentService, IPaymentWebhookService paymentWebhookService)
        {
            _paymentService = paymentService;
            _paymentWebhookService = paymentWebhookService;
        }

        [HttpPost("initiate")]
        [Authorize]
        public async Task<ActionResult<InitiatePaymentResponse>> InitiatePayment(InitiatePaymentModel model)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _paymentService.InitiatePaymentAsync(studentId, model);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpPost("paymob")]
        public async Task<ActionResult> PaymobWebhook(PaymobWebhookRequest request, string hmac)
        {
            if (request.Obj.ValueKind != JsonValueKind.Object)
                return BadRequest(new ApiResponse(400, "Invalid webhook request."));

            var result = await _paymentWebhookService.ProcessTransactionAsync(request.Obj, hmac);

            if (!result.Succeeded)
                return StatusCode(500, new ApiResponse(500, result.Message));


            return Ok();
        }
    }
}
