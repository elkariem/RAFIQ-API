using Microsoft.Extensions.Options;
using RAFIQ.Application.Configurations;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Fav;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Services.Core;
using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Offline;
using RAFIQ.Domain.Entities.CourseModule.Online;
using RAFIQ.Domain.Enums;

namespace RAFIQ.Infrastructure.Services.Core
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepository _repository;
        private readonly IUnitOfWork _rafiqUnitOfWork;
        private readonly IOptions<ThumbnailOptions> _options;

        public WishlistService(IWishlistRepository repository, IUnitOfWork rafiqUnitOfWork, IOptions<ThumbnailOptions> options)
        {
            _repository = repository;
            _rafiqUnitOfWork = rafiqUnitOfWork;
            _options = options;
        }

        public async Task<ServiceResult<FavCourse>> AddFavCourseAsync(FavCourseDTO favCourse)
        {
            var wishlist = await GetWishlistAsync(favCourse.WishlistId);

            if (favCourse.CourseType == CourseType.Online)
            {
                var onlineCourse = await _rafiqUnitOfWork.Repository<OnlineCourse>().GetByIdAsync(favCourse.FavCourseId);

                if (onlineCourse is null)
                    return new ServiceResult<FavCourse>() { Succeeded = false, Message = "Online course not found" };

                var category = await _rafiqUnitOfWork.Repository<CourseCategory>().GetByIdAsync(onlineCourse.CourseCategoryId);

                var existingFavCourse = wishlist.FavCourses.FirstOrDefault(fc => fc.CourseId == favCourse.FavCourseId && fc.CourseType == favCourse.CourseType);

                if (existingFavCourse is not null)
                    return new ServiceResult<FavCourse>() { Succeeded = false, Message = "Course already in wishlist" };

                var newFavCourse = new FavCourse()
                {
                    CourseId = favCourse.FavCourseId,
                    Title = onlineCourse.Title,
                    Description = onlineCourse.Description,
                    Thumbnail = $"{_options.Value.BaseUrl}{onlineCourse.ThumbnailStorageKey}",
                    Price = onlineCourse.OnlineCoursePrice,
                    CourseType = favCourse.CourseType,
                    CourseCategory = category.Name
                };

                wishlist.FavCourses.Add(newFavCourse);

                var updatedWishlist = await _repository.AddOrUpdateWishlistAsync(wishlist);

                return new ServiceResult<FavCourse>() { Succeeded = true, Data = newFavCourse };
            }
            else if (favCourse.CourseType == CourseType.Offline)
            {
                var batch = await _rafiqUnitOfWork.Repository<Batch>().GetByIdAsync(favCourse.FavCourseId);

                if (batch is null)
                    return new ServiceResult<FavCourse>() { Succeeded = false, Message = "Batch not found" };

                var category = await _rafiqUnitOfWork.Repository<CourseCategory>().GetByIdAsync(batch.CourseCategoryId);

                var existingFavCourse = wishlist.FavCourses.FirstOrDefault(fc => fc.CourseId == favCourse.FavCourseId && fc.CourseType == favCourse.CourseType);

                if (existingFavCourse is not null)
                    return new ServiceResult<FavCourse>() { Succeeded = false, Message = "Course already in wishlist" };

                var newFavCourse = new FavCourse()
                {
                    CourseId = favCourse.FavCourseId,
                    Title = batch.CourseTitle,
                    Description = batch.Description,
                    Thumbnail = $"{_options.Value.BaseUrl}{batch.ThumbnailStorageKey}",
                    Price = batch.Price,
                    CourseType = favCourse.CourseType,
                    CourseCategory = category.Name
                };

                wishlist.FavCourses.Add(newFavCourse);

                var updatedWishlist = await _repository.AddOrUpdateWishlistAsync(wishlist);

                return new ServiceResult<FavCourse>() { Succeeded = true, Data = newFavCourse };
            }
            else
                return new ServiceResult<FavCourse>() { Succeeded = false, Message = "Invalid course type" };      
            
        }

        public async Task<Wishlist> GetWishlistAsync(string id)
        {
            var wishlist = await _repository.GetWishlistByIdAsync(id);

            if (wishlist is null)
                return new Wishlist() { Id = id, FavCourses = new List<FavCourse>() };

            return wishlist;
        }

        public async Task<ServiceResult<FavCourse>> RemoveFavCourseAsync(FavCourseDTO favCourse)
        {
            var wishlist = await _repository.GetWishlistByIdAsync(favCourse.WishlistId);

            if (wishlist is null)
                return new ServiceResult<FavCourse>() { Succeeded = false, Message = "Wishlist not found" };

            var favCourseToRemove = wishlist.FavCourses.FirstOrDefault(fc => fc.CourseId == favCourse.FavCourseId && fc.CourseType == favCourse.CourseType);

            if (favCourseToRemove is null)
                return new ServiceResult<FavCourse>() { Succeeded = false, Message = "Course not found in wishlist" };

            wishlist.FavCourses.Remove(favCourseToRemove);

            if(wishlist.FavCourses.Count == 0)
            {
                var removed = await _repository.RemoveWishlistAsync(wishlist.Id);

                if (!removed)
                    return new ServiceResult<FavCourse>() { Succeeded = false, Message = "Last fav course removed, but Failed to remove wishlist" };
               
                return new ServiceResult<FavCourse>() { Succeeded = true, Data = favCourseToRemove };
            }

            await _repository.AddOrUpdateWishlistAsync(wishlist);

            return new ServiceResult<FavCourse>() { Succeeded = true, Data = favCourseToRemove };
        }

    }
}
