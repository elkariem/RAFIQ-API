using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.APIs.Errors;
using RAFIQ.Application.DTOs.Fav;
using RAFIQ.Application.Services.Core;

namespace RAFIQ.APIs.Controllers
{
    public class WishlistController : ApisControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Wishlist>> GetWishlist(string id)
        {
            var wishlist = await _wishlistService.GetWishlistAsync(id);

            return Ok(wishlist);
        }

        [HttpPost("add-fav-course")]
        public async Task<ActionResult<FavCourse>> AddToWishlist(FavCourseDTO favCourse)
        {
            var result = await _wishlistService.AddFavCourseAsync(favCourse);

            if(!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpDelete("remove-fav-course")]
        public async Task<ActionResult<string>> RemoveFromWishlist(FavCourseDTO favCourse)
        {
            var result = await _wishlistService.RemoveFavCourseAsync(favCourse);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Message);
        }
    }
}
