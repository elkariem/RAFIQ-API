using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.APIs.DTOs;
using RAFIQ.APIs.Errors;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Course;
using RAFIQ.Application.DTOs.Course.Batch;
using RAFIQ.Application.DTOs.Course.Online;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.DTOs.Order;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Application.Services.Core;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using System.Security.Claims;

namespace RAFIQ.APIs.Controllers
{
    public class BatchController : ApisControllerBase
    {
        private readonly IBatchService _batchService;

        public BatchController(IBatchService batchService)
        {
            _batchService = batchService;
        }

        [HttpGet("batches")]
        public async Task<ActionResult<PaginationResponse<BatchResponse>>> GetAllBatches([FromQuery] CourseSpecParams specParams)
        {
            var result = await _batchService.GetAllBatchesAsync(specParams);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BatchResponse>> GetBatch(int id)
        {
            var result = await _batchService.GetBatchAsync(id);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

        [HttpPost("batch")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<BatchResponse>> AddBatch(BatchDTO batch)
        {

            var newBatch = new BatchModel()
            {
                CourseTitle = batch.CourseTitle,
                Description = batch.Description,
                ThumbnailSnapshot = new ThumbnailSnapshot { Thumbnail = batch.ThumbnailSnapshot.OpenReadStream(), Name = batch.ThumbnailSnapshot.FileName, Length = batch.ThumbnailSnapshot.Length },
                Round = batch.Round,
                LocationSnapShot = batch.LocationSnapShot,
                Price = batch.Price,
                StartDate = batch.StartDate,
                EndDate = batch.EndDate,
                MaxCapacity = batch.MaxCapacity,
                CourseCategoryId = batch.CourseCategoryId,
                InstructorId = batch.InstructorId,
            };

            var result = await _batchService.AddBatchAsync(newBatch);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpPost("batch-schedule")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<BatchScheduleResponse>> AddBatchSchedule([FromForm] BatchScheduleDTO batchSchedule) 
        {
            var newBatchSchedule = new BatchScheduleModel()
            {
                Day = batchSchedule.Day,
                StartTime = batchSchedule.StartTime,
                EndTime = batchSchedule.EndTime,
                BatchId = batchSchedule.BatchId,
            };

            var result = await _batchService.AddBatchScheduleAsync(newBatchSchedule);

            if(!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpPost("{batchId:int}/batch-order")]
        [Authorize(Roles = "Student")]
        public async Task<ActionResult<BatchOrderResponse>> AddOrderForBatchEnrollment(int batchId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _batchService.CreateOrderForBatchEnrollmentAsync(batchId, userId);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);

        }

        [HttpGet("batch-enrollments")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PaginationResponse<BatchEnrollmentResponse>>> GetAllBatchEnrollments([FromQuery] BatchEnrollmentSpecParams specParams)
        {
            var result = await _batchService.GetAllBatchEnrollmentsAsync(specParams);

            if (!result.Succeeded)
                return NotFound(new ApiResponse(404, result.Message));

            return Ok(result.Data);
        }

    }
}
