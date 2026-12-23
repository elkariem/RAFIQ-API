using RAFIQ.Application.DTOs.Fav;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence
{
    public interface IWishlistRepository
    {
        Task<Wishlist?> GetWishlistByIdAsync(string id);
        Task<Wishlist?> AddOrUpdateWishlistAsync(Wishlist wishlist);
        Task<bool> RemoveWishlistAsync(string id);
    }
}
