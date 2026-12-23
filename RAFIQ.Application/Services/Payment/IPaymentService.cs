using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services.Payment
{
    public interface IPaymentService
    {
        Task<ServiceResult<InitiatePaymentResponse>> InitiatePaymentAsync(string studentId, InitiatePaymentModel model);
    }
}
