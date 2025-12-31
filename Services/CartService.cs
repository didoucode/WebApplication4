using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using WebApplication4.Models;

namespace WebApplication4.Services
{
    public class CartService
    {
        private const string CookieName = "CartId";

        private readonly IDistributedCache _cache;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<CartService> _logger;

        public CartService(
            IDistributedCache cache,
            IHttpContextAccessor httpContextAccessor,
            ILogger<CartService> logger)
        {
            _cache = cache;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        //  CLÉ REDIS 
        private string CartKey => $"cart_{GetOrCreateCartId()}";

        private string GetOrCreateCartId()
        {
            var context = _httpContextAccessor.HttpContext!;
            var request = context.Request;
            var response = context.Response;

            if (request.Cookies.TryGetValue(CookieName, out var cartId))
            {
                _logger.LogInformation($"✅ Cookie existant : {cartId}");
                return cartId;
            }

            cartId = Guid.NewGuid().ToString();
            _logger.LogInformation($"🆕 Nouveau CartId : {cartId}");

            response.Cookies.Append(CookieName, cartId, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(30),
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                Secure = false, // true seulement en HTTPS
                Path = "/"
            });

            return cartId;
        }

        public async Task<CartSession> GetCartAsync()
        {
            var json = await _cache.GetStringAsync(CartKey);

            if (string.IsNullOrEmpty(json))
            {
                _logger.LogWarning($"⚠️ Panier vide pour {CartKey}");
                return new CartSession();
            }

            _logger.LogInformation($"✅ Panier récupéré : {CartKey}");
            return JsonSerializer.Deserialize<CartSession>(json)!;
        }

        public async Task AddToCartAsync(int productId, string name, string? imageUrl, decimal price, int quantity = 1)
        {
            _logger.LogCritical("🔥 AddToCartAsync APPELÉ");

            var cart = await GetCartAsync();

            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
                item.Quantity += quantity;
            else
                cart.Items.Add(new CartSessionItem
                {
                    ProductId = productId,
                    ProductName = name,
                    UnitPrice = price,
                    ImageUrl = imageUrl,
                    Quantity = quantity
                });

            await SaveCartAsync(cart);
        }

        public async Task RemoveAsync(int productId)
        {
            var cart = await GetCartAsync();
            cart.Items.RemoveAll(i => i.ProductId == productId);
            await SaveCartAsync(cart);
        }

        public async Task ClearAsync()
        {
            await _cache.RemoveAsync(CartKey);
            _logger.LogInformation($"🗑️ Panier supprimé : {CartKey}");
        }

        private async Task SaveCartAsync(CartSession cart)
        {
            var json = JsonSerializer.Serialize(cart);

            await _cache.SetStringAsync(
                CartKey,
                json,
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(30)
                });

            _logger.LogInformation($"💾 Panier sauvegardé : {CartKey} ({cart.Items.Count} items)");
        }
    }
}
