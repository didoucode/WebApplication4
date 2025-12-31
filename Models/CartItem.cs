using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication4.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public int CartId { get; set; }
        public Cart? Cart { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

       
        public int Quantity { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; } // Prix au moment de l'ajout

        public DateTime AddedAt { get; set; } = DateTime.Now;

        // Propriété calculée
        [NotMapped]
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}
