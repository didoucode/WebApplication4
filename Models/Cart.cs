namespace WebApplication4.Models
{
    public class Cart
    {
        public int Id { get; set; }

        
        public string UserId { get; set; } // Pour identifier l'utilisateur (ou SessionId)

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Relations
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
