using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication4.Data;
using WebApplication4.Models;

namespace WebApplication4.Pages.products
{
    public class CreateModel : PageModel
    {
        private readonly WebApplication4.Data.WebApplication4Context _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CreateModel(WebApplication4.Data.WebApplication4Context context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult OnGet()
        {
            // Charger la liste des catégories pour le dropdown
            Categories = new SelectList(_context.Categories, "Id", "Name");
            return Page();
        }

        [BindProperty]
        public Product Product { get; set; } = default!;

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public SelectList Categories { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Recharger les catégories en cas d'erreur
                Categories = new SelectList(_context.Categories, "Id", "Name");
                return Page();
            }

            // Gestion de l'upload de l'image
            if (ImageFile != null)
            {
                // Créer le chemin du dossier images/products
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");

                // Créer le dossier s'il n'existe pas
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Générer un nom de fichier unique
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + ImageFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Sauvegarder le fichier
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(fileStream);
                }

                // Enregistrer le chemin relatif dans la base de données
                Product.ImageUrl = "/images/products/" + uniqueFileName;
            }

            _context.Product.Add(Product);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}