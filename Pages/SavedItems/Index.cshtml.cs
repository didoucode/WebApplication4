using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using WebApplication4.Models;

namespace WebApplication4.Pages.SavedItems
{
    public class IndexModel : PageModel
    {
        private readonly WebApplication4Context _context;

        public IndexModel(WebApplication4Context context)
        {
            _context = context;
        }

        public List<SavedItem> SavedItems { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return Page();
            }

            SavedItems = await _context.SavedItems
                .Include(si => si.Product)
                    .ThenInclude(p => p.Category)
                .Where(si => si.UserId == userId)
                .OrderByDescending(si => si.SavedAt)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(int productId)
        {
            var product = await _context.Product.FindAsync(productId);
            if (product == null)
            {
                TempData["ErrorMessage"] = "Produit introuvable !";
                return RedirectToPage();
            }

            // Récupérer ou créer l'ID utilisateur depuis la session
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                userId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString("UserId", userId);
            }

            // Récupérer ou créer le panier
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new WebApplication4.Models.Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            // Vérifier si le produit est déjà dans le panier
            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

            if (existingItem != null)
            {
                // Augmenter la quantité
                existingItem.Quantity++;
            }
            else
            {
                // Ajouter un nouvel item
                var cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = 1,
                    UnitPrice = product.Price,
                    AddedAt = DateTime.Now
                };
                _context.CartItems.Add(cartItem);
            }

            cart.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"{product.Name} a été ajouté au panier!";
            return RedirectToPage();
        }
        public async Task<IActionResult> OnPostRemoveFromSavedAsync(int productId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToPage();
            }

            var savedItem = await _context.SavedItems
                .Include(si => si.Product)
                .FirstOrDefaultAsync(si => si.UserId == userId && si.ProductId == productId);

            if (savedItem != null)
            {
                _context.SavedItems.Remove(savedItem);
                await _context.SaveChangesAsync();

                TempData["InfoMessage"] = $"{savedItem.Product?.Name} a été retiré de vos favoris.";
            }

            return RedirectToPage();
        }

        /*public async Task<IActionResult> OnPostAddAllToCartAsync()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "Erreur de session !";
                return RedirectToPage();
            }

            var savedItems = await _context.SavedItems
                .Include(si => si.Product)
                .Where(si => si.UserId == userId)
                .ToListAsync();

            if (!savedItems.Any())
            {
                TempData["InfoMessage"] = "Aucun produit à ajouter.";
                return RedirectToPage();
            }

            // Récupérer ou créer le panier
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            int addedCount = 0;
            foreach (var savedItem in savedItems)
            {
                if (savedItem.Product == null) continue;

                var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == savedItem.ProductId);

                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    var cartItem = new CartItem
                    {
                        CartId = cart.Id,
                        ProductId = savedItem.ProductId,
                        Quantity = 1,
                        UnitPrice = savedItem.Product.Price,
                        AddedAt = DateTime.Now
                    };
                    _context.CartItems.Add(cartItem);
                }
                addedCount++;
            }

            cart.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"{addedCount} produit(s) ajouté(s) au panier!";
            return RedirectToPage("/Cart/Index");
        }
        */
        public async Task<IActionResult> OnPostClearAllAsync()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToPage();
            }

            var savedItems = await _context.SavedItems
                .Where(si => si.UserId == userId)
                .ToListAsync();

            _context.SavedItems.RemoveRange(savedItems);
            await _context.SaveChangesAsync();

            TempData["InfoMessage"] = "Tous les favoris ont été supprimés.";
            return RedirectToPage();
        }
    }
}