namespace WebApplication4.Models
{
    public class Category
    {
        public int Id { get; set; }

        
        public string Name { get; set; }

        // Image de la catégorie
        public string? ImageUrl { get; set; }


        // Lien avec Departement
       // public int DepartementId { get; set; }
       // public Departement Departement { get; set; }

        // Navigation
        public ICollection<Product>? Products { get; set; }
    }
}
