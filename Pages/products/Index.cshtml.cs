using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using WebApplication4.Models;
using WebApplication4.Services;

namespace WebApplication4.Pages.products
{
    public class IndexModel : PageModel
    {
        private readonly WebApplication4Context _context;
        private readonly CartService _cartService;

        public IndexModel(
            WebApplication4Context context,
            CartService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        public IList<Product> Product { get; set; } = new List<Product>();

        public async Task OnGetAsync()
        {
            Product = await _context.Product.ToListAsync();
        }

        // 👇 Handler pour ajouter au panier
        public async Task<IActionResult> OnPostAddToCartAsync(int productId)
        {
            var product = await _context.Product.FindAsync(productId);

            if (product == null)
                return NotFound();

            await _cartService.AddToCartAsync(
                product.Id,
                product.Name,
                 product.ImageUrl,
                product.Price,
                 
                1);

            return RedirectToPage();
        }
    }
}
