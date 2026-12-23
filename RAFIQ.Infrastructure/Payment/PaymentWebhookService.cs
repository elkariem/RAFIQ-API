using Microsoft.Extensions.Options;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Persistence.Specifications.PaymentSpecs;
using RAFIQ.Application.Services.Core;
using RAFIQ.Application.Services.Payment;
using RAFIQ.Domain.Entities.PaymentModule;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Payment.Data;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RAFIQ.Infrastructure.Payment
{
    public class PaymentWebhookService : IPaymentWebhookService
    {
        private readonly IUnitOfWork _rafiqUnitOfWork;
        private readonly IPaymentHmacService _paymobHmacService;
        private readonly IOptions<PaymobOptions> _paymobOptions;
        private readonly IOnlineCourseService _onlineCourseService;
        private readonly IBatchService _batchService;

        public PaymentWebhookService(IUnitOfWork rafiqUnitOfWork, IPaymentHmacService paymobHmacService, IOptions<PaymobOptions> paymobOptions, IOnlineCourseService onlineCourseService, IBatchService batchService)
        {
            _rafiqUnitOfWork = rafiqUnitOfWork;
            _paymobHmacService = paymobHmacService;
            _paymobOptions = paymobOptions;
            _onlineCourseService = onlineCourseService;
            _batchService = batchService;
        }

        public async Task<ServiceResult<bool>> ProcessTransactionAsync(JsonElement transaction, string receivedHmac)
        {
            // 1. Validate transaction JSON
            if (transaction.ValueKind != JsonValueKind.Object)
                return new ServiceResult<bool>() {Succeeded = false, Message = "Invalid transaction data." };

            // 2. Validate received HMAC
            if (string.IsNullOrWhiteSpace(receivedHmac))
                return new ServiceResult<bool>() { Succeeded = false, Message = "HMAC is missing." };

            // 3. Verify HMAC
            var isValidHmac = _paymobHmacService.VerifyTransactionHmac(transaction, receivedHmac);

            if (!isValidHmac)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid HMAC signature." };

            if (!transaction.TryGetProperty("id", out var transactionIdElement) || !transactionIdElement.TryGetInt64(out var transactionId) || transactionId <= 0)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid Paymob transaction ID." };

            // 5. Extract Paymob Order ID
            if (!transaction.TryGetProperty("order", out var orderElement) ||
                orderElement.ValueKind != JsonValueKind.Object ||
                !orderElement.TryGetProperty("id", out var orderIdElement) ||
                !orderIdElement.TryGetInt64(out var paymobOrderId) ||
                paymobOrderId <= 0)
            {
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid Paymob order ID." };
            }

            // 6. Find PaymentAttempt using Paymob Order ID
            var spec = new PaymentAttemptWithPaymobOrderIdSpecification(paymobOrderId);

            var paymentAttempt = await _rafiqUnitOfWork.Repository<PaymentAttempt>().GetByIdWithSpecAsync(spec);

            if (paymentAttempt is null)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Payment attempt not found." };

            // 7. Extract transaction status

            if (!transaction.TryGetProperty("success", out var successElement) ||
                (successElement.ValueKind != JsonValueKind.True &&
                 successElement.ValueKind != JsonValueKind.False))
            {
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid transaction success status." };
            }

            if (!transaction.TryGetProperty("pending", out var pendingElement) ||
                (pendingElement.ValueKind != JsonValueKind.True &&
                 pendingElement.ValueKind != JsonValueKind.False))
            {
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid transaction pending status." };
            }

            if (!transaction.TryGetProperty("is_refunded", out var refundedElement) ||
                (refundedElement.ValueKind != JsonValueKind.True &&
                 refundedElement.ValueKind != JsonValueKind.False))
            {
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid refund status." };
            }

            if (!transaction.TryGetProperty("is_voided", out var voidedElement) ||
                (voidedElement.ValueKind != JsonValueKind.True &&
                 voidedElement.ValueKind != JsonValueKind.False))
            {
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid void status." };
            }

            if (!transaction.TryGetProperty("is_auth", out var authElement) ||
                (authElement.ValueKind != JsonValueKind.True &&
                authElement.ValueKind != JsonValueKind.False))
            {
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid authorization status." };
            }

            // 8. Read values
            bool isSuccessful = successElement.GetBoolean();
            bool isPending = pendingElement.GetBoolean();
            bool isRefunded = refundedElement.GetBoolean();
            bool isVoided = voidedElement.GetBoolean();
            bool isAuth = authElement.GetBoolean();

            // 9. Extract amount_cents

            if (!transaction.TryGetProperty("amount_cents", out var amountElement) ||
                !amountElement.TryGetInt64(out var amountCents) ||
                amountCents <= 0)
            {
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid transaction amount." };
            }

            // 10. Extract currency

            if (!transaction.TryGetProperty("currency", out var currencyElement) ||
                currencyElement.ValueKind != JsonValueKind.String)
            {
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid transaction currency." };
            }

            var transactionCurrency = currencyElement.GetString();

            if (string.IsNullOrWhiteSpace(transactionCurrency))
                return new ServiceResult<bool>() { Succeeded = false, Message = "Transaction currency is missing." };

            // 11. Get Payment

            var payment = await _rafiqUnitOfWork.Repository<RAFIQ.Domain.Entities.PaymentModule.Payment>().GetByIdAsync(paymentAttempt.PaymentId);

            if (payment is null)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Payment not found" };

            // 12. Get Order

            var order = await _rafiqUnitOfWork.Repository<Order>().GetByIdAsync(payment.OrderId);

            if (order is null)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Order not found" };

            // 13. Validate amount

            var expectedAmountCents = order.Amount * 100m;

            if (expectedAmountCents != amountCents)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Transaction amount does not match order amount." };

            // 14. Validate currency

            if (!string.Equals(order.currency, transactionCurrency, StringComparison.OrdinalIgnoreCase))
                return new ServiceResult<bool>() { Succeeded = false, Message = "Transaction currency does not match order currency." };

            // 15. Extract Integration ID

            if (!transaction.TryGetProperty("integration_id", out var integrationElement) ||
                !integrationElement.TryGetInt32(out var integrationId))
            {
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid integration ID." };
            }

            // 16. Get expected Integration ID

            int expectedIntegrationId = paymentAttempt.PaymentMethod switch
            {
                PaymentMethod.Card => _paymobOptions.Value.CardIntegrationId,

                PaymentMethod.Wallet => _paymobOptions.Value.WalletIntegrationId,

                PaymentMethod.Fawry => _paymobOptions.Value.FawryIntegrationId,

                _ => 0
            };

            if (expectedIntegrationId <= 0)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Invalid configured payment integration." };

            // 17. Validate Integration ID

            if (integrationId != expectedIntegrationId)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Payment integration does not match." };


            if (!isSuccessful && !isPending && !isRefunded && !isVoided && !isAuth)
            {
                try
                {
                    await _rafiqUnitOfWork.BeginTransactionAsync();

                    paymentAttempt.Status = PaymentAttemptStatus.Failed;

                    paymentAttempt.PaymobTransactionId = transactionId.ToString();

                    paymentAttempt.CompletedAt = DateTime.Now;

                    if (transaction.TryGetProperty("data", out var dataElement) && dataElement.ValueKind == JsonValueKind.String)
                        paymentAttempt.FailureReason = dataElement.GetString();
                    else
                        paymentAttempt.FailureReason = "Payment was declined by Paymob.";

                    await _rafiqUnitOfWork.CompleteAsync();

                    await _rafiqUnitOfWork.CommitTransactionAsync();

                    return new ServiceResult<bool>() { Succeeded = true, Message = "Payment failed. The order is still awaiting payment." };
                }
                catch (Exception)
                {
                    await _rafiqUnitOfWork.RollbackTransactionAsync();

                    return new ServiceResult<bool>() { Succeeded = false,Message = "An error occurred while processing the failed payment." };
                }
            }

            // 18. Determine whether payment is eligible for completion

            bool isEligibleForPayment = isSuccessful && !isPending && !isRefunded && !isVoided && !isAuth;

            // Check if this transaction was already processed

            var transactionIdString = transactionId.ToString();

            var transactionSpec = new PaymentAttemptWithTransactionIdSpecification(transactionIdString);

            var existingTransaction = await _rafiqUnitOfWork.Repository<PaymentAttempt>().GetByIdWithSpecAsync(transactionSpec);

            if (existingTransaction is not null)
                return new ServiceResult<bool>() { Succeeded = true, Data = true, Message = "Transaction has already been processed." };


            // Validate PaymentAttempt status

            if (paymentAttempt.Status != PaymentAttemptStatus.Pending)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Payment attempt is not pending." };

            // Validate Payment status

            if (payment.PaymentStatus != PaymentStatus.Pending)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Payment is not pending." };

            // Validate Order status

            if (order.OrderStatus != OrderStatus.PendingPayment)
                return new ServiceResult<bool>() { Succeeded = false, Message = "Order is not awaiting payment." };



            if (!isEligibleForPayment)
                return new ServiceResult<bool>() { Succeeded = true, Data = false, Message = "Transaction is not eligible for payment completion." };

            try
            {
                // 1. Begin Database Transaction
                await _rafiqUnitOfWork.BeginTransactionAsync();

                // 2. Update PaymentAttempt
                paymentAttempt.Status = PaymentAttemptStatus.Succeeded;
                paymentAttempt.PaymobTransactionId = transactionId.ToString();
                paymentAttempt.CompletedAt = DateTime.Now;

                // 3. Update Payment
                payment.PaymentStatus = PaymentStatus.Succeeded;
                payment.PaidAt = DateTime.Now;

                // 4. Update Order
                order.OrderStatus = OrderStatus.Paid;

                // 5. Create or activate Enrollment
                ServiceResult<bool> enrollmentResult;

                if (order.CourseId.HasValue)
                    enrollmentResult = await _onlineCourseService.CreateOnlineEnrollmentAsync(order);
                else if (order.BatchId.HasValue)
                    enrollmentResult = await _batchService.CreateBatchEnrollmentAsync(order);
                else
                    enrollmentResult = new ServiceResult<bool>() { Succeeded = false, Message = "Order does not contain a valid course or batch."};

                // 6. Check Enrollment Result
                if (!enrollmentResult.Succeeded)
                {
                    await _rafiqUnitOfWork.RollbackTransactionAsync();

                    return new ServiceResult<bool>() { Succeeded = false, Message = enrollmentResult.Message };
                }

                // 7. Save all changes
                await _rafiqUnitOfWork.CompleteAsync();

                // 8. Commit Transaction
                await _rafiqUnitOfWork.CommitTransactionAsync();

                return new ServiceResult<bool>() {Succeeded = true, Data = true, Message = "Payment completed and enrollment activated successfully." };
            }
            catch (Exception)
            {
                await _rafiqUnitOfWork.RollbackTransactionAsync();

                return new ServiceResult<bool>() {Succeeded = false, Message = "An error occurred while processing the payment." };
            }

        }
    }
}
