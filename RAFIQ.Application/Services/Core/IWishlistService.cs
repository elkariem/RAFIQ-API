using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Fav;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services.Core
{
    public interface IWishlistService
    {
        Task<Wishlist> GetWishlistAsync(string id);
        Task<ServiceResult<FavCourse>> AddFavCourseAsync(FavCourseDTO favCourse);
        Task<ServiceResult<FavCourse>> RemoveFavCourseAsync(FavCourseDTO favCourse);
    }
}
