using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication4.Models;
using WebApplication4.Services;
using System.Linq;

namespace WebApplication4.Pages.Cart
{
    public class IndexModel : PageModel
    {
        private readonly CartService _cartService;

        public IndexModel(CartService cartService)
        {
            _cartService = cartService;
        }

        public CartSession Cart { get; set; } = new();
        public decimal SubTotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }

        public async Task OnGetAsync()
        {
            // 🔹 Lecture depuis Redis via CartId
            Cart = await _cartService.GetCartAsync();

            SubTotal = Cart.Items.Sum(i => i.TotalPrice);
            Tax = SubTotal * 0.20m; // TVA 20%
            Total = SubTotal + Tax;
        }

        // 🔹 Supprimer un produit (Redis)
        public async Task<IActionResult> OnPostRemoveAsync(int productId)
        {
            await _cartService.RemoveAsync(productId);
            return RedirectToPage();
        }

        // 🔹 Vider le panier (Redis)
        public async Task<IActionResult> OnPostClearAsync()
        {
            await _cartService.ClearAsync();
            return RedirectToPage();
        }
    }
}
