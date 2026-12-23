using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Course;
using RAFIQ.Application.DTOs.Course.Batch;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.DTOs.Order;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Domain.Entities.PaymentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services.Core
{
    public interface IBatchService
    {
        Task<ServiceResult<BatchResponse>> GetBatchAsync(int id);
        Task<ServiceResult<PaginationResponse<BatchResponse>>> GetAllBatchesAsync(CourseSpecParams specParams);
        Task<ServiceResult<BatchResponse>> AddBatchAsync(BatchModel model);
        Task<ServiceResult<BatchScheduleResponse>> AddBatchScheduleAsync(BatchScheduleModel model);
        Task<ServiceResult<BatchOrderResponse>> CreateOrderForBatchEnrollmentAsync(int batchId, string studentId);
        Task<ServiceResult<bool>> CreateBatchEnrollmentAsync(Order order);
        Task<ServiceResult<PaginationResponse<BatchEnrollmentResponse>>> GetAllBatchEnrollmentsAsync(BatchEnrollmentSpecParams specParams);
    }
}
