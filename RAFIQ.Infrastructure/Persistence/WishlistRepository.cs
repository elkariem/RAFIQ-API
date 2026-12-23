using RAFIQ.Application.DTOs.Fav;
using RAFIQ.Application.Persistence;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Persistence
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly IDatabase _database;

        public WishlistRepository(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }
        public async Task<Wishlist?> AddOrUpdateWishlistAsync(Wishlist wishlist)
        {
            var CreatedOrUpdated = await _database.StringSetAsync(wishlist.Id, JsonSerializer.Serialize(wishlist), TimeSpan.FromDays(1));
            if (!CreatedOrUpdated) return null;
            return await GetWishlistByIdAsync(wishlist.Id);
        }

        public async Task<Wishlist?> GetWishlistByIdAsync(string id)
        {
            var wishlist = await _database.StringGetAsync(id);
            return wishlist.IsNull ? null : JsonSerializer.Deserialize<Wishlist>(wishlist);
        }

        public async Task<bool> RemoveWishlistAsync(string id)
        {
            return await _database.KeyDeleteAsync(id);
        }

       
    }
}
