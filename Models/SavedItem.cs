using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication4.Models
{
    public class SavedItem
    {
            [Key]
            public int Id { get; set; }

            [Required]
            [StringLength(450)]
            public string UserId { get; set; } = string.Empty;

            [Required]
            public int ProductId { get; set; }

            [Required]
            public DateTime SavedAt { get; set; }

            // Navigation properties
            [ForeignKey("ProductId")]
            public virtual Product? Product { get; set; }
        }
    }