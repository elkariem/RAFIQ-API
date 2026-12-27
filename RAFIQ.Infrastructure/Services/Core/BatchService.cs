using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Course;
using RAFIQ.Application.DTOs.Course.Batch;
using RAFIQ.Application.DTOs.Enroll;
using RAFIQ.Application.DTOs.Order;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Persistence.Specifications;
using RAFIQ.Application.Persistence.Specifications.Batch;
using RAFIQ.Application.Persistence.Specifications.BatchSpecs;
using RAFIQ.Application.Persistence.Specifications.OrderSpecs;
using RAFIQ.Application.Persistence.Specifications.PaymentSpecs;
using RAFIQ.Application.Services.Core;
using RAFIQ.Application.Services.Storage;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.PaymentModule;
using RAFIQ.Domain.Entities.StudentModule;
using RAFIQ.Domain.Enums;
using RAFIQ.Infrastructure.Identity;
using System.Security.Principal;

namespace RAFIQ.Infrastructure.Services.Core
{
    public class BatchService : IBatchService
    {
        private readonly IUnitOfWork _rafiqUnitOfWork;
        private readonly UserManager<AppUser> _userManager;
        private readonly IFileStorageService _fileStorageService;
        private readonly IValidator<ThumbnailSnapshot> _thumbValidator;
        private readonly ILogger<BatchService> _logger;
        private readonly IMapper _mapper;

        public BatchService(IUnitOfWork rafiqUnitOfWork, UserManager<AppUser> userManager, IFileStorageService fileStorageService, IValidator<ThumbnailSnapshot> thumbValidator, ILogger<BatchService> logger, IMapper mapper)
        {
            _rafiqUnitOfWork = rafiqUnitOfWork;
            _userManager = userManager;
            _fileStorageService = fileStorageService;
            _thumbValidator = thumbValidator;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<ServiceResult<BatchResponse>> GetBatchAsync(int id)
        {
            var spec = new BatchWithRelatedDataSpecification(id);

            var batch = await _rafiqUnitOfWork.Repository<Batch>().GetByIdWithSpecAsync(spec);

            if (batch == null)
                return new ServiceResult<BatchResponse>() { Succeeded = false, Message = "Batch not found." };

            var mappedBatch = _mapper.Map<Batch, BatchResponse>(batch);

            return new ServiceResult<BatchResponse>(){ Succeeded = true, Data = mappedBatch };
        }

        public async Task<ServiceResult<PaginationResponse<BatchResponse>>> GetAllBatchesAsync(CourseSpecParams specParams)
        {
            var batchSpec = new BatchWithRelatedDataSpecification(specParams);

            var batches = await _rafiqUnitOfWork.Repository<Batch>().GetAllWithSpecAsync(batchSpec);

            if (!batches.Any())
                return new ServiceResult<PaginationResponse<BatchResponse>>() { Succeeded = false, Message = "No batches found." };

            var mappedBatches = _mapper.Map<IEnumerable<Batch>, IEnumerable<BatchResponse>>(batches);

            var countSpec = new BatchWithFilterationForCountSpecification(specParams);

            var count = await _rafiqUnitOfWork.Repository<Batch>().GetCountWithSpecAsync(countSpec);

            var response = new PaginationResponse<BatchResponse>()
            {
                PageIndex = specParams.PageIndex,
                PageSize = specParams.PageSize,
                Count = count,
                Data = mappedBatches,
            };

            return new ServiceResult<PaginationResponse<BatchResponse>>(){ Succeeded = true, Data = response };
        }

        public async Task<ServiceResult<BatchResponse>> AddBatchAsync(BatchModel model)  
        {
            var realInstructor = await _userManager.FindByIdAsync(model.InstructorId);

            if (realInstructor is null)
                return new ServiceResult<BatchResponse>() { Succeeded = false, Message = "Instructor is not found" };

            var instructorBatchSpec = new InstructorActiveBatchSpecification(model.InstructorId, model.StartDate, model.EndDate);

            var existingBatch = await _rafiqUnitOfWork.Repository<Batch>().GetByIdWithSpecAsync(instructorBatchSpec);

            if (existingBatch is not null)
                return new ServiceResult<BatchResponse>() {Succeeded = false, Message = "Instructor is already assigned to another batch during this period."};

            if (model.StartDate >= model.EndDate)
                return new ServiceResult<BatchResponse>() { Succeeded = false, Message = "Start Date must be before end date." };

            var validatorResult = await _thumbValidator.ValidateAsync(model.ThumbnailSnapshot);

            if (!validatorResult.IsValid)
                throw new ValidationException(validatorResult.Errors);

            var realCourseCategory = await _rafiqUnitOfWork.Repository<CourseCategory>().GetByIdAsync(model.CourseCategoryId);

            if (realCourseCategory is null || !realCourseCategory.IsActive)
                return new ServiceResult<BatchResponse>() { Succeeded = false, Message = "Selected Course Category is not available." };

            var spec = new BatchWithRoundSpecification(model.Round);

            var existingRound = await _rafiqUnitOfWork.Repository<Batch>().GetByIdWithSpecAsync(spec);

            if (existingRound is not null)
                return new ServiceResult<BatchResponse>() { Succeeded = false, Message = "Round is already exist." };

            string? storageKey = null;

            try
            {
                storageKey = await _fileStorageService.UploadAsync(model.ThumbnailSnapshot.Thumbnail, "Thumbnails", model.ThumbnailSnapshot.Name, StorageType.Public);


                var newBatch = new Batch()
                {
                    CourseTitle = model.CourseTitle,
                    MaxCapacity = model.MaxCapacity,
                    Capacity = model.Capacity,
                    CourseCategoryId = model.CourseCategoryId,
                    Price = model.Price,
                    Round = model.Round,
                    Description = model.Description,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    InstructorId = model.InstructorId,
                    ThumbnailStorageKey = storageKey,
                    LocationSnapShot = model.LocationSnapShot,
                    BatchStatus = model.BatchStatus,
                };
               
                await _rafiqUnitOfWork.Repository<Batch>().AddAsync(newBatch);
                await _rafiqUnitOfWork.CompleteAsync();
                return new ServiceResult<BatchResponse> { Succeeded = true, Data = _mapper.Map<Batch, BatchResponse>(newBatch) };
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Failed to create batch for Course Category {CourseCategory}", model.CourseCategoryId);

                if (storageKey is not null)
                {
                    try
                    {
                        await _fileStorageService.DeleteAsync(storageKey, "Thumbnails", StorageType.Public);
                    }
                    catch (Exception cleanUpEx)
                    {
                        _logger.LogError(cleanUpEx, "Failed to delete Thumbnail. StorageKey: {storageKey}", storageKey);
                    }
                }
                return new ServiceResult<BatchResponse>() { Succeeded = false, Message = "Batch creation failed." };
            }

        }

        public async Task<ServiceResult<BatchScheduleResponse>> AddBatchScheduleAsync(BatchScheduleModel model)
        {
            var realBatch = await _rafiqUnitOfWork.Repository<Batch>().GetByIdAsync(model.BatchId);

            if (realBatch is null)
                return new ServiceResult<BatchScheduleResponse>() { Succeeded = false, Message = "BatchSchedule is not found." };

            if (model.StartTime >= model.EndTime)
                return new ServiceResult<BatchScheduleResponse>() { Succeeded = false, Message = "Start time must be before end time." };

            var spec = new BatchScheduleConflictSpecification(model.BatchId, model.Day, model.StartTime, model.EndTime);

            var conflictingSchedules = await _rafiqUnitOfWork.Repository<BatchSchedule>().GetAllWithSpecAsync(spec);

            if (conflictingSchedules.Any())
                return new ServiceResult<BatchScheduleResponse>() { Succeeded = false, Message = "Schedule conflicts with an existing schedule." };

            var newBatchSchedule = new BatchSchedule
            {
                StartTime = model.StartTime,
                EndTime = model.EndTime,
                BatchId = model.BatchId,
                Day = model.Day
            };

            await _rafiqUnitOfWork.Repository<BatchSchedule>().AddAsync(newBatchSchedule);

            await _rafiqUnitOfWork.CompleteAsync();

            return new ServiceResult<BatchScheduleResponse> { Succeeded = true, Data = _mapper.Map<BatchSchedule, BatchScheduleResponse>(newBatchSchedule) };
        }

        public async Task<ServiceResult<BatchOrderResponse>> CreateOrderForBatchEnrollmentAsync(int batchId, string studentId)
        {
            var batch = await _rafiqUnitOfWork.Repository<Batch>().GetByIdAsync(batchId);

            if (batch is null)
                return new ServiceResult<BatchOrderResponse>() { Succeeded = false, Message = "Batch is not found!" };

            if (batch.Capacity >= batch.MaxCapacity)
                return new ServiceResult<BatchOrderResponse>() { Succeeded = false, Message = "Batch is full." };

            if (batch.BatchStatus == BatchStatus.NotAvailable)
                return new ServiceResult<BatchOrderResponse>() { Succeeded = false, Message = "Batch is not available now." };

            var spec = new BatchOrderSpecifications(studentId, batchId);

            var existingOrder = await _rafiqUnitOfWork.Repository<Order>().GetByIdWithSpecAsync(spec);

            if (existingOrder is not null)
            {
                if (existingOrder.OrderStatus == OrderStatus.Paid)
                    return new ServiceResult<BatchOrderResponse>() { Succeeded = false, Message = "You are already paid this batch!" };

                if (existingOrder.OrderStatus == OrderStatus.PendingPayment)
                    return new ServiceResult<BatchOrderResponse>() { Succeeded = true, Message = "You are already ordered, Go to payment!", Data = _mapper.Map<Order, BatchOrderResponse>(existingOrder) };
            }

            var batchOrder = new Order()
            {
                Amount = batch.Price,
                BatchId = batchId,
                StudentId = studentId
            };

            await _rafiqUnitOfWork.Repository<Order>().AddAsync(batchOrder);
            await _rafiqUnitOfWork.CompleteAsync();

            return new ServiceResult<BatchOrderResponse>() { Succeeded = true, Message = "Created successfully, Go to payment :)", Data = _mapper.Map<Order, BatchOrderResponse>(batchOrder) };
        }

        public async Task<ServiceResult<bool>> CreateBatchEnrollmentAsync(Order order)
        {
            if (order is null)
            {
                return new ServiceResult<bool>
                {
                    Succeeded = false,
                    Message = "Order not found."
                };
            }

            if (order.OrderStatus != OrderStatus.Paid ||
                order.BatchId is null ||
                order.CourseId is not null)
            {
                return new ServiceResult<bool>
                {
                    Succeeded = false,
                    Message = "Invalid paid batch order."
                };
            }

            var paymentSpec = new PaymentWithAttemptsSpecification(order.Id);

            var payment = await _rafiqUnitOfWork.Repository<Domain.Entities.PaymentModule.Payment>().GetByIdWithSpecAsync(paymentSpec);

            if (payment is null || payment.PaymentStatus != PaymentStatus.Succeeded)
            {
                return new ServiceResult<bool>
                {
                    Succeeded = false,
                    Message = "Payment has not been completed successfully."
                };
            }

            var batch = await _rafiqUnitOfWork.Repository<Batch>().GetByIdAsync(order.BatchId.Value);

            if (batch is null)
            {
                return new ServiceResult<bool>
                {
                    Succeeded = false,
                    Message = "Batch not found."
                };
            }

            if (batch.BatchStatus != BatchStatus.Available)
            {
                return new ServiceResult<bool>
                {
                    Succeeded = false,
                    Message = "Batch is not available."
                };
            }

            var enrollmentSpec = new BatchEnrollmentSpecifications(order.StudentId, batch.Id);

            var existingEnrollment = await _rafiqUnitOfWork.Repository<Enrollment>().GetByIdWithSpecAsync(enrollmentSpec);

            if (existingEnrollment is not null)
            {
                if (existingEnrollment.EnrollmentStatus == EnrollmentStatus.Active)
                {
                    return new ServiceResult<bool>
                    {
                        Succeeded = true,
                        Data = true,
                        Message = "Student is already enrolled in this batch."
                    };
                }

                existingEnrollment.EnrollmentStatus = EnrollmentStatus.Active;
                batch.Capacity++;
            }
            else
            {
                var enrollment = new Enrollment
                {
                    StudentId = order.StudentId,
                    BatchId = batch.Id,
                    CourseId = null,
                    EnrollmentStatus = EnrollmentStatus.Active
                };

                await _rafiqUnitOfWork.Repository<Enrollment>().AddAsync(enrollment);
                batch.Capacity++;
            }

            return new ServiceResult<bool>
            {
                Succeeded = true,
                Data = true,
                Message = "Student enrolled successfully."
            };
        }

        public async Task<ServiceResult<PaginationResponse<BatchEnrollmentResponse>>> GetAllBatchEnrollmentsAsync(BatchEnrollmentSpecParams specParams)
        {
            var spec = new BatchEnrollmentSpecifications(specParams);

            var enrollments = await _rafiqUnitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(spec);

            if (!enrollments.Any())
                return new ServiceResult<PaginationResponse<BatchEnrollmentResponse>>() { Succeeded = false, Message = "No batch enrollments found." };

            var mappedEnrollments = _mapper.Map<IEnumerable<Enrollment>, IEnumerable<BatchEnrollmentResponse>>(enrollments);

            var response = new PaginationResponse<BatchEnrollmentResponse>()
            {
                PageIndex = specParams.PageIndex,
                PageSize = specParams.PageSize,
                Count = enrollments.Count(),
                Data = mappedEnrollments
            };

            return new ServiceResult<PaginationResponse<BatchEnrollmentResponse>>() { Succeeded = true, Data = response };
        }

    }
}
