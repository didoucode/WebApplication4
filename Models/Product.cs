using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace WebApplication4.Models
{
    public class Product
    
        {
            public int Id { get; set; }

            [Required]
            [StringLength(100)]
            public string? Name { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }


        [StringLength(500)]
            public string? Description { get; set; }

            [DataType(DataType.Date)]
            public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Image du produit
        public string? ImageUrl { get; set; }

        // Relation avec Category
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
    }


