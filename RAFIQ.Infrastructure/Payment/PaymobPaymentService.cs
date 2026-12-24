using Microsoft.AspNetCore.Identity;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Payment;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Application.Persistence.Specifications.PaymentSpecs;
using RAFIQ.Application.Services.Payment;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Entities.PaymentModule;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Payment
{
    public class PaymobPaymentService : IPaymentService
    {
        private readonly IUnitOfWork _rafiqUnitOfWork;
        private readonly IPaymentGateway _paymobGateway;
        private readonly UserManager<AppUser> _userManager;

        public PaymobPaymentService(IUnitOfWork rafiqUnitOfWork, IPaymentGateway paymobGateway, UserManager<AppUser> userManager)
        {
            _rafiqUnitOfWork = rafiqUnitOfWork;
            _paymobGateway = paymobGateway;
            _userManager = userManager;
        }

        public async Task<ServiceResult<InitiatePaymentResponse>> InitiatePaymentAsync(string studentId, InitiatePaymentModel model)
        {
            // 1. Get Order
            var order = await _rafiqUnitOfWork.Repository<Order>().GetByIdAsync(model.OrderId);

            if (order is null)
                return new ServiceResult<InitiatePaymentResponse>() { Succeeded = false, Message = "Order not found." };
            
            // 2. Check Order Ownership
            if (order.StudentId != studentId)
                return new ServiceResult<InitiatePaymentResponse>() { Succeeded = false, Message = "You are not authorized to pay for this order." };

            // 3. Check Order Status
            if (order.OrderStatus != OrderStatus.PendingPayment)
                return new ServiceResult<InitiatePaymentResponse>() { Succeeded = false, Message = "This order is not available for payment." };


            //// 5. Get Student
            var student = await _userManager.FindByIdAsync(studentId);

            // 6. Get Item Information
            string itemName;
            string itemDescription;

            if (order.CourseId.HasValue && !order.BatchId.HasValue)
            {
                var course = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdAsync(order.CourseId.Value);

                if (course is null)
                    return new ServiceResult<InitiatePaymentResponse>() { Succeeded = false, Message = "Course not found." };

                if (course.OnlineCourseStatus != OnlineCourseStatus.Available)
                    return new ServiceResult<InitiatePaymentResponse>() { Succeeded = false, Message = "Course is not available." };

                itemName = course.Title;
                itemDescription = course.Description;
            }
            else if (order.BatchId.HasValue && !order.CourseId.HasValue)
            {
                var batch = await _rafiqUnitOfWork.Repository<Batch>().GetByIdAsync(order.BatchId.Value);

                if (batch is null)
                    return new ServiceResult<InitiatePaymentResponse>() { Succeeded = false, Message = "Batch not found." };

                if (batch.BatchStatus != BatchStatus.Available)
                    return new ServiceResult<InitiatePaymentResponse>() { Succeeded = false, Message = "Batch is not available." };

                    if (batch.Capacity >= batch.MaxCapacity)
                    return new ServiceResult<InitiatePaymentResponse>() { Succeeded = false, Message = "Batch is full." };

                itemName = batch.CourseTitle;
                itemDescription = batch.Description;
            }
            else
            {
                return new ServiceResult<InitiatePaymentResponse>() { Succeeded = false, Message = "Order must contain exactly one course or batch." };
            }

            // 7. Get or Create Payment
            var paymentSpec = new PaymentWithAttemptsSpecification(order.Id);

            var payment = await _rafiqUnitOfWork.Repository<Domain.Entities.PaymentModule.Payment>().GetByIdWithSpecAsync(paymentSpec);

            if (payment is null)
            {
                payment = new Domain.Entities.PaymentModule.Payment() { OrderId = order.Id };

                await _rafiqUnitOfWork.Repository<Domain.Entities.PaymentModule.Payment>().AddAsync(payment);
                await _rafiqUnitOfWork.CompleteAsync();
            }

            // 8. Check Payment Status
            if (payment.PaymentStatus != PaymentStatus.Pending)
                return new ServiceResult<InitiatePaymentResponse>() { Succeeded = false, Message = "This payment is not pending." };

            // 9. Check Unknown Payment Attempts
            //var unknownAttempt = payment.PaymentAttempts.FirstOrDefault(x => x.Status == PaymentAttemptStatus.Unknown);

            //if (unknownAttempt is not null)
            //    return new ServiceResult<InitiatePaymentResponse>() {Succeeded = false, Message = "A previous payment attempt has an unknown result. Please contact support before trying again." };

            //10. Check Pending Payment Attempts
            var pendingAttempt = payment.PaymentAttempts.FirstOrDefault(x => x.Status == PaymentAttemptStatus.Pending);

            if (pendingAttempt is not null)
            {
                if (pendingAttempt.PaymentMethod == model.PaymentMethod && !string.IsNullOrWhiteSpace(pendingAttempt.CheckoutUrl))
                {
                    return new ServiceResult<InitiatePaymentResponse>
                    {
                        Succeeded = true,
                        Data = new InitiatePaymentResponse
                        {
                            PaymentId = payment.Id,
                            PaymentAttemptId = pendingAttempt.Id,
                            CheckoutUrl = pendingAttempt.CheckoutUrl
                        }
                    };
                }

                return new ServiceResult<InitiatePaymentResponse>() { Succeeded = false, Message = "Another payment attempt is already in progress." };
            }

            // 11. Create New Payment Attempt
            var paymentAttempt = new PaymentAttempt()
            {
                PaymentId = payment.Id,
                PaymentMethod = model.PaymentMethod,
            };

            await _rafiqUnitOfWork.Repository<PaymentAttempt>().AddAsync(paymentAttempt);
            await _rafiqUnitOfWork.CompleteAsync();

            // 12. Prepare Gateway Request
            var gatewayRequest = new PaymentGatewayModel
            {
                OrderReference = $"ORDER-{order.Id}-ATTEMPT-{paymentAttempt.Id}",
                Amount = order.Amount,
                Currency = order.currency,
                PaymentMethod = model.PaymentMethod,

                CustomerEmail = student.Email,
                CustomerFirstName = student.UserName,
                CustomerLastName = "NA",
                CustomerPhoneNumber = student.PhoneNumber,

                ItemName = itemName,
                ItemDescription = itemDescription
            };

            // 13. Initiate Payment With Paymob
            try
            {
                var gatewayResponse = await _paymobGateway.InitiatePaymentAsync(gatewayRequest);

                // 14. Validate Gateway Response
                if (gatewayResponse is null ||
                    string.IsNullOrWhiteSpace(gatewayResponse.ProviderReference) ||
                    string.IsNullOrWhiteSpace(gatewayResponse.CheckoutUrl))
                {
                    throw new InvalidOperationException(
                        "Payment gateway returned an invalid response.");
                }

                // 15. Update Payment Attempt
                paymentAttempt.PaymobIntentionId = gatewayResponse.ProviderReference;

                paymentAttempt.CheckoutUrl = gatewayResponse.CheckoutUrl;

                paymentAttempt.PaymobOrderId = gatewayResponse.ProviderOrderId;

                await _rafiqUnitOfWork.CompleteAsync();

                // 16. Return Response
                return new ServiceResult<InitiatePaymentResponse>()
                {
                    Succeeded = true,
                    Message = "Payment initiated successfully.",
                    Data = new InitiatePaymentResponse()
                    {
                        PaymentId = payment.Id,
                        PaymentAttemptId = paymentAttempt.Id,
                        CheckoutUrl = paymentAttempt.CheckoutUrl
                    }
                };
            }
            catch (Exception ex)
            {
                //paymentAttempt.Status = PaymentAttemptStatus.Unknown;

                paymentAttempt.FailureReason = "The payment gateway response was not received. The payment result is unknown.";

                await _rafiqUnitOfWork.CompleteAsync();

                return new ServiceResult<InitiatePaymentResponse>() {Succeeded = false, Message = "We could not confirm the payment initiation result. Please contact support before retrying." };
            }
        }
    }
}
