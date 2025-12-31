using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using WebApplication4.Models;
using WebApplication4.Services;

namespace WebApplication4.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly WebApplication4Context _context;
        private readonly CartService _cartService;

        public IndexModel(
            ILogger<IndexModel> logger,
            WebApplication4Context context,
            CartService cartService)
        {
            _logger = logger;
            _context = context;
            _cartService = cartService;
        }
        public CartSession Cart { get; set; } = new();

        public IList<Product> Products { get; set; } = new List<Product>();
        public IList<Category> Categories { get; set; } = new List<Category>();
        public List<int> SavedProductIds { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? SelectedCategoryId { get; set; }

        public Product? LatestProduct { get; set; }

        public async Task OnGetAsync()
        {
            Categories = await _context.Categories.ToListAsync();

            var productsQuery = _context.Product.AsQueryable();

            if (SelectedCategoryId.HasValue)
                productsQuery = productsQuery
                    .Where(p => p.CategoryId == SelectedCategoryId.Value);

            if (!string.IsNullOrWhiteSpace(SearchString))
                productsQuery = productsQuery
                    .Where(p => p.Name.Contains(SearchString) ||
                               (p.Description != null && p.Description.Contains(SearchString)));

            Products = await productsQuery
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            LatestProduct = Products.FirstOrDefault();

            // 🔹 Favoris → même identifiant que le panier (CartId)
            var cartId = Request.Cookies["CartId"];
            if (!string.IsNullOrEmpty(cartId))
            {
                SavedProductIds = await _context.SavedItems
                    .Where(si => si.UserId == cartId)
                    .Select(si => si.ProductId)
                    .ToListAsync();
            }
        }

        // 🟢 PANIER → REDIS + CartId
        public async Task<IActionResult> OnPostAddToCartAsync(int productId)
        {
            var product = await _context.Product.FindAsync(productId);
            if (product == null)
            {
                TempData["ErrorMessage"] = "Produit introuvable";
                return RedirectToPage();
            }

            await _cartService.AddToCartAsync(
                product.Id,
                product.Name,
                product.ImageUrl,
                product.Price,
                1
            );

            TempData["SuccessMessage"] = $"{product.Name} ajouté au panier";
            return RedirectToPage();
        }

        // 🟢 FAVORIS → DB (UserId = CartId)
        public async Task<IActionResult> OnPostSaveForLaterAsync(int productId)
        {
            var product = await _context.Product.FindAsync(productId);
            if (product == null)
                return RedirectToPage();

            var cartId = Request.Cookies["CartId"];
            if (string.IsNullOrEmpty(cartId))
                return RedirectToPage();

            var exists = await _context.SavedItems
                .AnyAsync(si => si.UserId == cartId && si.ProductId == productId);

            if (!exists)
            {
                _context.SavedItems.Add(new SavedItem
                {
                    UserId = cartId,
                    ProductId = productId,
                    SavedAt = DateTime.Now
                });
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "Ajouté aux favoris";
            return RedirectToPage();
        }
    }
}
